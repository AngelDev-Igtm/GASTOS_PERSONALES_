using System.Data.SQLite;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class MigracionTests
    {
        [TestMethod]
        public void MigracionConservaLaSemillaCompleta()
        {
            using (var db = new BaseSintetica())
            {
                db.Script("schema_v1");
                db.Script("seed");
                const string categorias = "SELECT json_array(id_categoria,nombre,tipo,descripcion,estado) FROM Categoria ORDER BY id_categoria";
                const string metodos = "SELECT json_array(id_metodo,nombre,descripcion,estado) FROM MetodoPago ORDER BY id_metodo";
                const string parametros = "SELECT json_array(clave,valor) FROM Configuracion ORDER BY clave";
                var categoriasV1 = db.Columna(categorias);
                var metodosV1 = db.Columna(metodos);
                var parametrosV1 = db.Columna(parametros);
                Assert.HasCount(26, categoriasV1);
                Assert.HasCount(5, metodosV1);
                Assert.HasCount(4, parametrosV1);

                db.Script("migration_001_to_002");

                Assert.AreEqual(2L, db.Entero("PRAGMA user_version"));
                CollectionAssert.AreEqual(categoriasV1, db.Columna(categorias));
                CollectionAssert.AreEqual(metodosV1, db.Columna(metodos));
                CollectionAssert.AreEqual(parametrosV1, db.Columna(parametros));
            }
        }

        [TestMethod]
        public void MigraDesdeV1YConservaPresupuesto()
        {
            using (var db = new BaseSintetica())
            using (var limpia = new BaseSintetica())
            {
                db.Script("schema_v1");
                Assert.AreEqual(1L, db.Entero("PRAGMA user_version"));
                Assert.AreEqual(6L, db.Entero("SELECT count(*) FROM pragma_table_list WHERE strict=1"));
                Assert.AreEqual(4L, db.Entero("SELECT count(*) FROM sqlite_schema WHERE type='index' AND sql IS NOT NULL"));
                Assert.AreEqual(3L, db.Entero("SELECT count(*) FROM sqlite_schema WHERE type='trigger'"));
                Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM sqlite_schema WHERE type='view'"));
                Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM pragma_table_info('Movimiento') WHERE name='id_cuenta'"));
                db.CrearUsuario();
                db.Ejecutar("INSERT INTO Categoria(id_categoria,nombre,tipo) VALUES(@p0,@p1,@p2)", 8, "Prueba", "GASTO");
                db.Ejecutar("INSERT INTO Presupuesto VALUES(@p0,@p1,@p2,@p3,@p4)", 7, 1, 8, "2026-01", 5432);
                db.Script("migration_001_to_002");
                limpia.Script("schema");
                Assert.AreEqual(2L, db.Entero("PRAGMA user_version"));
                CollectionAssert.AreEqual(Catalogo.Estructura(limpia), Catalogo.Estructura(db));
                Assert.AreEqual(5432L, db.Entero("SELECT limite_centimos FROM Presupuesto WHERE id_presupuesto=7 AND id_usuario=1 AND id_categoria=8 AND periodo='2026-01'"));
                Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM pragma_foreign_key_check"));
            }
        }

        [TestMethod]
        public void RechazaRepeticionSinCambiosParciales()
        {
            using (var db = new BaseSintetica())
            {
                db.Script("schema_v1");
                db.Script("migration_001_to_002");
                VerificarRechazo(db, 2);
            }
        }

        [TestMethod]
        public void RechazaV1ConMovimientoYConservaDatos()
        {
            using (var db = new BaseSintetica())
            {
                db.Script("schema_v1");
                db.CrearUsuario();
                db.Ejecutar("INSERT INTO Categoria(nombre,tipo) VALUES(@p0,@p1)", "Prueba", "GASTO");
                db.Ejecutar("INSERT INTO MetodoPago(nombre) VALUES(@p0)", "Prueba");
                db.Ejecutar("INSERT INTO Movimiento(id_usuario,id_categoria,id_metodo,tipo,monto_centimos,fecha,descripcion) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",
                    1, 1, 1, "GASTO", 123, "2026-01-01", "Ejemplo");
                VerificarRechazo(db, 1);
                Assert.AreEqual(123L, db.Entero("SELECT monto_centimos FROM Movimiento WHERE id_movimiento=1"));
            }
        }

        private static void VerificarRechazo(BaseSintetica db, long version)
        {
            var antes = Catalogo.Estructura(db);
            var ex = Assert.ThrowsExactly<SQLiteException>(() => db.Script("migration_001_to_002"));
            StringAssert.Contains(ex.Message, "Se requiere version 1");
            Assert.AreEqual(version, db.Entero("PRAGMA user_version"));
            CollectionAssert.AreEqual(antes, Catalogo.Estructura(db));
            Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM sqlite_temp_schema WHERE name LIKE '_validar_migracion%'"));
        }
    }
}
