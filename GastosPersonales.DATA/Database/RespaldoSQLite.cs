using System;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.AccessControl;
using System.Security.Principal;
using GastosPersonales.CORE.Services;

namespace GastosPersonales.DATA.Database
{
    public sealed partial class InicializadorBaseDatos
    {
        public const int VersionActual=5;

        private static void ExigirRutaLocal(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || ruta.Length<4 || ruta[1]!=':' || ruta[2]!='\\' ||
                ruta.IndexOf(':',2)>=0 || Path.GetFullPath(ruta)!=ruta ||
                new DriveInfo(Path.GetPathRoot(ruta)).DriveType!=DriveType.Fixed)
                throw new ArgumentException("Usa una ruta absoluta en un disco local fijo.");
            for (string parte=ruta; parte!=null; parte=Path.GetDirectoryName(parte))
            {
                if (parte.EndsWith(".") || parte.EndsWith(" "))
                    throw new ArgumentException("El nombre del archivo o de la carpeta no es válido.");
                try
                {
                    if ((File.GetAttributes(parte)&FileAttributes.ReparsePoint)!=0)
                        throw new ArgumentException("No se admiten enlaces ni carpetas redirigidas.");
                }
                catch (FileNotFoundException) { }
                catch (DirectoryNotFoundException) { }
            }
        }

        private void ValidarArchivo(string ruta)
        {
            if (fabrica.EsPrueba && !string.Equals(Path.GetDirectoryName(ruta),fabrica.DirectorioRespaldos,StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Usa únicamente la carpeta Backups de FINANCE-Pruebas-V5.");
            ExigirRutaLocal(ruta);
            if (!string.Equals(Path.GetExtension(ruta),".db",StringComparison.OrdinalIgnoreCase) ||
                string.Equals(ruta,fabrica.Ruta,StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Elige un archivo .db diferente de la base activa.");
            foreach (string sufijo in new[]{"-wal","-shm","-journal"})
                if (Existe(ruta+sufijo)) throw new IOException("La copia tiene archivos auxiliares.");
        }

        private static void Restringir(string archivo)
        {
            using (var usuario=WindowsIdentity.GetCurrent())
            {
                var permisos=new FileSecurity();
                permisos.SetAccessRuleProtection(true,false);
                permisos.AddAccessRule(new FileSystemAccessRule(usuario.User,FileSystemRights.FullControl,AccessControlType.Allow));
                File.SetAccessControl(archivo,permisos);
            }
        }

        private static void Autenticar(SQLiteConnection db,SesionUsuario sesion,string clave)
        {
            if (sesion==null || string.IsNullOrEmpty(clave) || clave.Length>128)
                throw new InvalidOperationException("Se requiere la sesión y la contraseña.");
            using (var cmd=new SQLiteCommand(@"SELECT password_hash,password_salt,iteraciones FROM Usuario
                WHERE id_usuario=@id AND nombre_usuario=@nombre AND estado=1",db))
            {
                cmd.Parameters.AddWithValue("@id",sesion.IdUsuario);
                cmd.Parameters.AddWithValue("@nombre",sesion.NombreUsuario);
                using (var r=cmd.ExecuteReader())
                {
                    if (!r.Read() || r.GetInt64(2)<1 || r.GetInt64(2)>int.MaxValue ||
                        !new PasswordHasher().Verificar(clave,r.GetString(0),r.GetString(1),(int)r.GetInt64(2)))
                        throw new InvalidOperationException("Comprueba el titular y la contraseña de la base o del respaldo.");
                }
            }
        }

        private static void Bloquear(SQLiteConnection db)
        {
            ExigirTexto(db,"PRAGMA journal_mode","delete");
            ExigirTexto(db,"PRAGMA locking_mode=EXCLUSIVE","exclusive");
            Ejecutar(db,"BEGIN EXCLUSIVE");
            Ejecutar(db,"COMMIT");
            Verificar(db,VersionActual);
        }

        public void CrearRespaldo(AutenticacionService acceso,string actual,string destino)
        {
            var sesion=acceso.SesionActual ?? throw new InvalidOperationException("Sesión cerrada.");
            ValidarArchivo(destino);
            if (Existe(destino)) throw new ArgumentException("Elige otro nombre. No se sobrescriben copias.");
            using (var db=fabrica.Abrir())
            {
                Bloquear(db);
                Autenticar(db,sesion,actual);
                if (acceso.SesionActual!=sesion) throw new InvalidOperationException("La sesión cambió.");
                byte[] identidad=null;
                PublicarTemporal(Path.GetDirectoryName(destino),destino,t=>
                {
                    Respaldar(db,t,VersionActual);
                    identidad=Identificar(t);
                });
                try { GuardarSello(identidad); }
                catch (Exception error)
                {
                    throw new InvalidOperationException("Copia creada sin acreditar. Repite el respaldo con otro nombre antes de usar la recuperación de emergencia.",error);
                }
            }
        }

        // Solo se migra la copia privada de trabajo. La contraseña de la base en uso
        // se conserva aunque el respaldo hubiera sido creado con otra contraseña.
        public string Restaurar(AutenticacionService acceso,string actual,string archivo,string claveCopia)
        {
            var sesion=acceso.SesionActual ?? throw new InvalidOperationException("Sesión cerrada.");
            ValidarArchivo(archivo);
            using (var db=fabrica.Abrir()) Autenticar(db,sesion,actual);
            string temporal=Path.Combine(Path.GetDirectoryName(fabrica.Ruta),"restaurar-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temporal);
            try
            {
                var trabajo=new ConexionSQLite(Path.Combine(temporal,"copia.db"),temporal);
                ExigirRutaLocal(temporal);
                using (var entrada=new FileStream(archivo,FileMode.Open,FileAccess.Read,FileShare.Read))
                using (var salida=new FileStream(trabajo.Ruta,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    if (entrada.Length<100 || entrada.Length>2147483648L)
                        throw new InvalidDataException("Tamaño no admitido.");
                    entrada.CopyTo(salida);
                }
                Restringir(trabajo.Ruta);
                new InicializadorBaseDatos(trabajo).Inicializar();
                using (var fuente=trabajo.Abrir())
                using (new FileStream(fabrica.Ruta+".init.lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
                using (var db=fabrica.Abrir())
                {
                    Bloquear(fuente);
                    Autenticar(fuente,sesion,string.IsNullOrEmpty(claveCopia)?actual:claveCopia);
                    Bloquear(db);
                    Autenticar(db,sesion,actual);
                    if (acceso.SesionActual!=sesion) throw new InvalidOperationException("La sesión cambió.");
                    ConservarClave(db,fuente);
                    Verificar(fuente,VersionActual);
                    Directory.CreateDirectory(fabrica.DirectorioRespaldos);
                    string preventiva=CopiaVerificada(db,VersionActual);
                    try
                    {
                        // La API de copia de SQLite escribe el destino en una transacción.
                        Transferir(fuente,db);
                        etapa?.Invoke("restauración aplicada");
                        Verificar(db,VersionActual);
                        Autenticar(db,sesion,actual);
                    }
                    catch (Exception error)
                    {
                        try
                        {
                            using (var anterior=ConexionSQLite.Conectar(preventiva,true)) Transferir(anterior,db);
                            Verificar(db,VersionActual);
                        }
                        catch (Exception recuperacion)
                        {
                            acceso.CerrarSesion();
                            throw new InvalidOperationException("Recuperación no confirmada. Cierra FINANCE y conserva la copia preventiva.",
                                new AggregateException(error,recuperacion));
                        }
                        throw new InvalidOperationException("No se completó la restauración. Se recuperó la base anterior.",error);
                    }
                    acceso.CerrarSesion();
                    return preventiva;
                }
            }
            finally
            {
                try
                {
                    ExigirRutaLocal(temporal);
                    foreach (string ruta in Directory.GetFiles(temporal))
                    {
                        string nombre=Path.GetFileName(ruta);
                        if (Regex.IsMatch(nombre,@"^(copia\.db(\.init\.lock|-journal|-shm|-wal)?|GastosPersonales-v[1-4]-[a-f0-9]{32}\.db)$"))
                        {
                            ExigirRutaLocal(ruta);
                            File.Delete(ruta);
                        }
                    }
                    Directory.Delete(temporal);
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                { System.Diagnostics.Trace.TraceWarning("FINANCE · No se pudo retirar el área temporal de restauración."); }
            }
        }

        private static void ConservarClave(SQLiteConnection vigente,SQLiteConnection destino)
        {
            using (var leer=new SQLiteCommand("SELECT password_hash,password_salt,iteraciones FROM Usuario WHERE id_usuario=1",vigente))
            using (var r=leer.ExecuteReader())
            using (var guardar=new SQLiteCommand(@"UPDATE Usuario SET password_hash=@h,password_salt=@s,iteraciones=@i
                WHERE id_usuario=1 AND estado=1",destino))
            {
                if (!r.Read()) throw new InvalidDataException();
                guardar.Parameters.AddWithValue("@h",r.GetString(0));
                guardar.Parameters.AddWithValue("@s",r.GetString(1));
                guardar.Parameters.AddWithValue("@i",r.GetInt64(2));
                if (guardar.ExecuteNonQuery()!=1) throw new InvalidDataException();
            }
        }

        public string CarpetaPruebas => fabrica.EsPrueba ? fabrica.DirectorioRespaldos : null;

        // La reserva pertenece al proceso, no al hilo de la interfaz. Windows la
        // libera también al terminar abruptamente. No borrar el archivo al salir.
        public IDisposable ReservarInstancia()
        {
            string archivo=fabrica.Ruta+".instancia";
            ExigirRutaLocal(archivo);
            ExigirRutaLocal(fabrica.DirectorioRespaldos);
            CrearCarpetaPrivada(Path.GetDirectoryName(archivo));
            CrearCarpetaPrivada(fabrica.DirectorioRespaldos);
            return new FileStream(archivo,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        }

        private static void CrearCarpetaPrivada(string ruta)
        {
            if (Directory.Exists(ruta)) return;
            using (var usuario=WindowsIdentity.GetCurrent())
            {
                var permisos=new DirectorySecurity();
                permisos.SetAccessRuleProtection(true,false);
                permisos.AddAccessRule(new FileSystemAccessRule(usuario.User,FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit|InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
                Directory.CreateDirectory(ruta,permisos);
            }
        }

        // DPAPI del usuario de Windows. Solo se protege el comprobante de origen.
        [StructLayout(LayoutKind.Sequential)]
        private struct Bloque
        {
            public int Longitud;
            public IntPtr Datos;
        }

        [DllImport("crypt32.dll",SetLastError=true)]
        private static extern bool CryptProtectData(ref Bloque entrada,IntPtr descripcion,IntPtr extra,
            IntPtr reservado,IntPtr aviso,int opciones,out Bloque salida);
        [DllImport("crypt32.dll",SetLastError=true)]
        private static extern bool CryptUnprotectData(ref Bloque entrada,IntPtr descripcion,IntPtr extra,
            IntPtr reservado,IntPtr aviso,int opciones,out Bloque salida);
        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr bloque);

        private static byte[] Proteger(byte[] datos,bool guardar)
        {
            var pin=GCHandle.Alloc(datos,GCHandleType.Pinned);
            Bloque salida=default(Bloque);
            try
            {
                var entrada=new Bloque { Datos=pin.AddrOfPinnedObject(), Longitud=datos.Length };
                var cero=IntPtr.Zero;
                bool correcto=guardar
                    ? CryptProtectData(ref entrada,cero,cero,cero,cero,1,out salida)
                    : CryptUnprotectData(ref entrada,cero,cero,cero,cero,1,out salida);
                if (!correcto) throw new InvalidDataException("No se pudo acreditar el perfil de recuperación.");
                var resultado=new byte[salida.Longitud];
                Marshal.Copy(salida.Datos,resultado,0,resultado.Length);
                return resultado;
            }
            finally
            {
                if (salida.Datos!=IntPtr.Zero) LocalFree(salida.Datos);
                pin.Free();
            }
        }

        private string Sello => fabrica.Ruta+".recuperacion";

        private byte[] Identificar(string copia)
        {
            using (var hash=SHA256.Create())
            using (var lectura=File.OpenRead(copia))
                return Encoding.UTF8.GetBytes("FINANCE-V5\n"+fabrica.Ruta.ToUpperInvariant()+"\n"+
                    Convert.ToBase64String(hash.ComputeHash(lectura)));
        }

        private void GuardarSello(byte[] identidad)
        {
            ExigirRutaLocal(Sello);
            string temporal=Sello+"."+Guid.NewGuid().ToString("N")+".tmp";
            byte[] datos=Proteger(identidad,true);
            try
            {
                using (var archivo=new FileStream(temporal,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    archivo.Write(datos,0,datos.Length);
                    archivo.Flush(true);
                }
                Restringir(temporal);
                if (Existe(Sello)) File.Replace(temporal,Sello,null);
                else File.Move(temporal,Sello);
            }
            finally { File.Delete(temporal); }
        }

        internal void RevocarSello()
        {
            ExigirRutaLocal(Sello);
            if (Existe(Sello)) File.Delete(Sello);
        }

        private void ComprobarSello(string copia)
        {
            ExigirRutaLocal(Sello);
            if (!Existe(Sello) || new FileInfo(Sello).Length>16384 ||
                !Proteger(File.ReadAllBytes(Sello),false).SequenceEqual(Identificar(copia)))
                throw new InvalidDataException("Selecciona el último respaldo manual acreditado de este perfil.");
        }

        public bool AdmiteRecuperacion()
        {
            ExigirRutaLocal(Sello);
            ExigirRutaLocal(fabrica.Ruta);
            if (!Existe(Sello) || !Existe(fabrica.Ruta)) return false;
            foreach (var sufijo in new[]{"-wal","-shm","-journal"})
                if (Existe(fabrica.Ruta+sufijo)) return false;
            if (new FileInfo(fabrica.Ruta).Length==0) return true;
            try
            {
                using (var db=ConexionSQLite.Conectar(fabrica.Ruta,true))
                {
                    long version=Numero(db,"PRAGMA user_version");
                    if (version!=VersionActual) return false;
                    return Textos(db,"PRAGMA integrity_check(1)").Single()!="ok";
                }
            }
            catch (SQLiteException error) when (error.ResultCode==SQLiteErrorCode.Corrupt ||
                                               error.ResultCode==SQLiteErrorCode.NotADb)
            {
                return true;
            }
        }

        public string Recuperar(string archivo,string titular,string clave)
        {
            ValidarArchivo(archivo);
            if (string.IsNullOrWhiteSpace(titular) || string.IsNullOrEmpty(clave) || clave.Length>128)
                throw new ArgumentException("Introduce titular y contraseña.");
            ExigirRutaLocal(fabrica.Ruta+".init.lock");
            using (new FileStream(fabrica.Ruta+".init.lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
            {
                if (!AdmiteRecuperacion()) throw new InvalidOperationException("No se ha confirmado daño físico recuperable.");
                string temporal=fabrica.Ruta+"."+Guid.NewGuid().ToString("N")+".tmp";
                string original=fabrica.Ruta+".original-"+Guid.NewGuid().ToString("N");
                try
                {
                    using (var entrada=new FileStream(archivo,FileMode.Open,FileAccess.Read,FileShare.Read))
                    {
                        if (entrada.Length<100 || entrada.Length>2147483648L) throw new InvalidDataException();
                        ComprobarSello(archivo);
                        using (var salida=new FileStream(temporal,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                        {
                            entrada.CopyTo(salida);
                            salida.Flush(true);
                        }
                    }
                    Restringir(temporal);
                    {
                        ComprobarSello(temporal);
                        using (var db=ConexionSQLite.Conectar(temporal,true)) Verificar(db,VersionActual);
                        var copia=new ConexionSQLite(temporal,fabrica.DirectorioRespaldos);
                        var acceso=new AutenticacionService(new GastosPersonales.DATA.Repositories.UsuarioRepository(copia),new PasswordHasher());
                        if (!acceso.IniciarSesion(titular,clave))
                            throw new InvalidOperationException("Titular o contraseña incorrectos.");
                        acceso.CerrarSesion();
                    }
                    ComprobarSello(temporal);
                    if (!AdmiteRecuperacion()) throw new InvalidOperationException("La base cambió.");
                    using (File.Open(fabrica.Ruta,FileMode.Open,FileAccess.ReadWrite,FileShare.None)) { }
                    File.Replace(temporal,fabrica.Ruta,original);
                    try
                    {
                        etapa?.Invoke("recuperación publicada");
                        using (var db=ConexionSQLite.Conectar(fabrica.Ruta,true)) Verificar(db,VersionActual);
                    }
                    catch (Exception verificacion)
                    {
                        try { File.Replace(original,fabrica.Ruta,null); }
                        catch (Exception reversion)
                        {
                            throw new IOException("Conserva el archivo original y solicita revisión.",
                                new AggregateException(verificacion,reversion));
                        }
                        throw;
                    }
                    return original;
                }
                finally { File.Delete(temporal); }
            }
        }
    }
}
