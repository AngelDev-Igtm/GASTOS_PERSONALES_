# FINANCE · Instalación, pruebas y recuperación en Windows

[Proyecto](../README.md) · [Manual de usuario](08-GuiaDeAcceso.md) · [Matriz de pruebas](14-PruebasFinales.md) · [Aceptación y límites](13-CierreDia5.md)

FINANCE es una aplicación local para Windows. El repositorio contiene el código fuente y los scripts. **No hay instalador, descarga oficial ni release v1.0.0.** La aceptación funcional corresponde a las compilaciones privadas `AceptacionDia5-03`.

| Punto de partida | Recorrido |
|---|---|
| Tengo acceso al repositorio | [Obtener el código](#obtener-el-código) → [Compilar](#compilar-en-visual-studio) → [Modo de pruebas](#modo-de-pruebas) |
| Recibí una carpeta de ejecución autorizada | [Verificar archivos](#carpeta-de-ejecución) → [Diagnóstico](#diagnóstico-temporal) → [Modo de pruebas](#modo-de-pruebas) |
| Quiero reproducir la matriz automatizada | [Preparar el entorno](#requisitos-del-sistema) → [Comandos de compilación y pruebas](#compilar-y-ejecutar-las-pruebas) |
| Necesito proteger o recuperar mis datos | [Ubicación de los datos](#ubicación-de-los-datos) → [Respaldos](#respaldos) → [Restauración](#restauración-con-sesión-abierta) → [Emergencia](#recuperación-de-emergencia) |

[Problemas frecuentes](#problemas-frecuentes) · [Seguridad](#seguridad-y-límites-de-confianza) · [Distribución](#límites-de-distribución)

## Requisitos del sistema

| Para qué | Requisitos |
|---|---|
| Ejecutar una carpeta ya preparada | Windows, .NET Framework 4.8, escritorio interactivo y permisos de escritura en el perfil local. Usa x64 en Windows de 64 bits o x86 para un proceso de 32 bits. |
| Guardar datos y copias | Disco local fijo, carpeta privada accesible y espacio suficiente para la base, los archivos auxiliares, las copias y el trabajo temporal. |
| Compilar | Visual Studio 2026 con **Desarrollo de escritorio de .NET**, herramientas de destino de .NET Framework 4.8 y MSBuild con soporte para soluciones `.slnx`. |
| Restaurar los paquetes declarados | Acceso a las fuentes NuGet configuradas o a una caché con los paquetes requeridos. |
| Ejecutar la batería | SDK de .NET con VSTest, Windows PowerShell y sesión interactiva para las pruebas gráficas. Algunas pruebas inician procesos secundarios de la arquitectura seleccionada. |

Los cuatro proyectos apuntan a .NET Framework 4.8. DATA usa [System.Data.SQLite.Core 1.0.119.0](../GastosPersonales.DATA/packages.config) y TESTS declara [MSTest 4.0.2](../GastosPersonales.TESTS/GastosPersonales.TESTS.csproj). El entorno inicial utilizó Visual Studio Community 2026 18.11.0, MSBuild 18.11 y SDK .NET 11.0.100. En la auditoría se usó el SDK 11.0.101. La recompilación final en Any CPU se verificó con Visual Studio 2026 18.12.2. Estas son referencias del entorno verificado.

## Obtener el código

1. En la página de GitHub del repositorio que estás consultando, selecciona **Code → HTTPS** y copia la URL de clonación. Si el repositorio es privado, necesitas permiso de lectura. Usa la URL sin credenciales.
2. En Visual Studio elige **Clonar un repositorio** y pega esa URL. Si prefieres Git, abre PowerShell en una carpeta donde aún no exista el directorio `FINANCE` y ejecuta el bloque siguiente.

```powershell
$repositorio = Read-Host 'Pega la URL HTTPS de GitHub'
if ($repositorio -notmatch '^https://github\.com/[a-zA-Z0-9-]+/[a-zA-Z0-9_.-]+$') {
    throw 'Copia la URL HTTPS desde el menú Code de GitHub.'
}
git clone $repositorio FINANCE
if ($LASTEXITCODE -ne 0) { throw 'No se pudo clonar el repositorio.' }
Set-Location -LiteralPath '.\FINANCE'
```

3. Comprueba que la raíz contenga [GASTOS PERSONALES.slnx](../GASTOS%20PERSONALES.slnx), los cuatro proyectos y la carpeta [database](../database/). Mantén esta estructura. Las referencias usan rutas relativas.

La copia de Git excluye las carpetas locales de compilación, el lanzador privado, los TRX y los datos del usuario. No busques `AceptacionDia5-03` en un clon nuevo.

## Compilar en Visual Studio

1. Abre **GASTOS PERSONALES.slnx**. En el Explorador de soluciones deben aparecer **GASTOS PERSONALES**, **GastosPersonales.CORE**, **GastosPersonales.DATA** y **GastosPersonales.TESTS**.
2. En el menú contextual de la solución, selecciona **Restaurar paquetes NuGet**. El proyecto DATA utiliza `packages.config` y TESTS utiliza `PackageReference`. Conserva las versiones declaradas.
3. Elige **Debug** y **Any CPU**. Comprueba que los cuatro proyectos estén marcados para compilar en el administrador de configuraciones.
4. En **Compilar**, selecciona **Recompilar solución**. Espera cuatro proyectos correctos, sin errores ni omisiones. Para generar una salida optimizada, repite con **Release**.
5. Busca `GASTOS PERSONALES.exe` en `GASTOS PERSONALES\bin\Debug\` o `GASTOS PERSONALES\bin\Release\`. Abre PowerShell en esa carpeta para [probar sin datos personales](#modo-de-pruebas).

> [!CAUTION]
> Compilar no inicia FINANCE. Si lo ejecutas desde el IDE sin argumentos, abre el perfil normal. El inicializador puede migrar una base compatible antes de que aparezca el acceso. Para practicar utiliza siempre `--pruebas`.

La solución se configura como **Any CPU**. Para fijar x86 o x64 se utiliza la propiedad `PlatformTarget` en los [comandos de prueba](#compilar-y-ejecutar-las-pruebas). No hace falta crear plataformas de solución adicionales.

## Carpeta de ejecución

Si ya tienes una copia autorizada, conserva juntos el ejecutable, su configuración y las dependencias. El ejecutable por sí solo es insuficiente. El siguiente ejemplo corresponde a x64. Para x86 cambia el nombre de la subcarpeta nativa por `x86`.

```text
x64/
├── GASTOS PERSONALES.exe
├── GASTOS PERSONALES.exe.config
├── GastosPersonales.CORE.dll
├── GastosPersonales.DATA.dll
├── System.Data.SQLite.dll
├── Probar-FINANCE.cmd
└── x64/
    └── SQLite.Interop.dll
```

El lanzador `Probar-FINANCE.cmd` forma parte de la carpeta privada de aceptación. Una compilación convencional puede incluir más archivos y ambas subcarpetas nativas. La aplicación incorpora los recursos y el proyecto DATA lleva los scripts necesarios para inicializar el esquema.

### Comprobar las compilaciones de aceptación

Las dos carpetas de referencia se prepararon localmente bajo `GASTOS PERSONALES/bin/AceptacionDia5-03/`. Compara la huella solo si vas a identificar uno de esos binarios exactos. Una compilación propia puede generar otra huella.

| Entorno | Carpeta | SHA-256 de GASTOS PERSONALES.exe |
|---|---|---|
| Windows con proceso de 32 bits | x86 | `74A9375A5A0875EC664F10D61C0901D017FF854EF37EA8E378AE7CA0BDC7050E` |
| Windows de 64 bits | x64 | `50D29C608D05AA7007AEC21EBD3CBE2653A5F6C5FE9368A26133EF4269F3FFCE` |

Desde la carpeta que contiene el ejecutable, consulta la huella en PowerShell.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath '.\GASTOS PERSONALES.exe'
```

### Diagnóstico temporal

El siguiente comando comprueba el ejecutable sin abrir el perfil normal. Crea una base temporal con un nombre aleatorio, comprueba el icono, registra un usuario sintético, vuelve a inicializar la base, verifica el acceso y retira los archivos al finalizar.

```powershell
$ejecutable = Join-Path (Get-Location) 'GASTOS PERSONALES.exe'
$proceso = Start-Process -FilePath $ejecutable -ArgumentList '--diagnostico-candidato' -WindowStyle Hidden -Wait -PassThru
if ($proceso.ExitCode -ne 0) { throw 'No superó el diagnóstico. No abrir datos reales.' }
```

El código de salida `0` indica que se completó el diagnóstico. El programa comprueba que el motor sea al menos SQLite 3.37.0, que el esquema esté en V5, que las claves foráneas estén activadas y que la biblioteca nativa proceda de la carpeta de la arquitectura correcta. Los ejecutables de aceptación cargaron SQLite 3.46.1. Para comprobar SQLite sin el recorrido de autenticación, sustituye el argumento por `--diagnostico-sqlite`.

## Modo de pruebas

En la carpeta de aceptación, haz doble clic en **Probar-FINANCE.cmd**. Si compilaste la solución, abre PowerShell en la carpeta del ejecutable y ejecuta esta orden. Ambas opciones usan el mismo argumento.

```powershell
& '.\GASTOS PERSONALES.exe' --pruebas
```

1. Verifica que **PRUEBAS** aparezca en el título de Registro, Acceso o Inicio. Si falta, cierra la aplicación y revisa la orden.
2. Crea un usuario ficticio cuando el perfil sea nuevo. Sigue el [ejercicio con dos cuentas](08-GuiaDeAcceso.md#un-mes-en-dos-cuentas).
3. Cierra y vuelve a abrir con el mismo argumento. Los datos de ensayo persisten. Las compilaciones x86 y x64 comparten este perfil de Windows. Cierra una antes de iniciar la otra.
4. Para comparar con una instalación vacía sin perder un ensayo anterior, utiliza otro perfil de Windows dedicado a pruebas.

El modo de ensayo restringe la base y el directorio de copias. No detecta si escribes datos reales o colocas un archivo personal en la carpeta de prueba. Usa solo información inventada. El [diagnóstico temporal](#diagnóstico-temporal) y las pruebas automatizadas crean sus propias bases independientes.

### Ejecución normal

Abrir el ejecutable sin argumentos utiliza el perfil normal del usuario de Windows. La primera apertura crea y comprueba la base si corresponde. Si hay una versión anterior compatible, puede actualizarla automáticamente. **Cambiar la carpeta del ejecutable no aísla los datos.** Antes de actualizar una instalación existente, conserva una copia verificada. No abras una V5 con un ejecutable anterior.

## Ubicación de los datos

Escribe `%LOCALAPPDATA%` en la barra de direcciones del Explorador de archivos para ubicar el directorio local de tu perfil. Las rutas proceden de [ConexionSQLite.cs](../GastosPersonales.DATA/Database/ConexionSQLite.cs).

| Uso | Perfil normal | Perfil de pruebas |
|---|---|---|
| Base | `%LOCALAPPDATA%\GastosPersonales\Data\GastosPersonales.db` | `%LOCALAPPDATA%\FINANCE-Pruebas-V5\Data\sintetica.db` |
| Copias automáticas | `%LOCALAPPDATA%\GastosPersonales\Backups` | `%LOCALAPPDATA%\FINANCE-Pruebas-V5\Backups` |
| Copias manuales | Archivo nuevo en una carpeta privada de un disco local fijo | Solo en la carpeta de copias del perfil de pruebas |

FINANCE reserva el perfil durante toda la ejecución. La presencia de un archivo `.instancia` o `.init.lock` al salir no demuestra que siga en uso. El sistema libera la reserva al finalizar el proceso. No borres estos archivos para forzar otra apertura. Para retirar una carpeta del programa, cierra FINANCE y separa únicamente los binarios. Conserva los directorios de datos y las copias.

### Qué ocurre con el esquema

El [inicializador](../GastosPersonales.DATA/Database/InicializadorBaseDatos.cs) crea una base nueva desde [schema.sql](../database/schema.sql) en V2 y [seed.sql](../database/seed.sql), verifica 26 categorías, 5 métodos de pago y 4 opciones, y aplica los pasos V2 → V3 → V4 → V5. No necesitas ejecutar SQL manualmente.

Para una base existente valida la versión, las definiciones, la integridad y las referencias. Antes de cada salto guarda una copia verificada. La migración desde V1 exige una base sin movimientos y el modo de diario `DELETE`. Si encuentra una estructura incompatible, conserva la base original y las copias disponibles para investigar el problema. Consulta el [inventario de V5](05-BaseDeDatos.md#ampliación-v5).

## Compilar y ejecutar las pruebas

Abre **Developer PowerShell** de Visual Studio en la raíz del repositorio. Restaura primero los paquetes declarados desde el IDE. La batería de navegación [busca el ejecutable de diagnóstico por arquitectura](../GastosPersonales.TESTS/IntegrationTests/NavegacionTests.cs) en `GASTOS PERSONALES/bin/Diagnostico/`. El segundo comando de MSBuild lo prepara para esa ejecución.

Ejecuta una combinación cada vez. El bloque usa Debug x64. Para las otras tres, cambia `$configuracion` entre `Debug` y `Release` y `$arquitectura` entre `x86` y `x64`. Repite el bloque completo en cada combinación para que la presentación y las pruebas correspondan a la misma compilación.

```powershell
$arquitectura = 'x64'
$configuracion = 'Debug'
$ejecucion = [guid]::NewGuid().ToString('N')
$intermedio = "/p:IntermediateOutputPath=obj/$configuracion/dia5/$arquitectura/"
msbuild 'GASTOS PERSONALES.slnx' /t:Rebuild $intermedio "/p:PlatformTarget=$arquitectura" "/p:Configuration=$configuracion"
if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación de la solución.' }
msbuild 'GASTOS PERSONALES/GASTOS PERSONALES.csproj' $intermedio "/p:Configuration=$configuracion" "/p:PlatformTarget=$arquitectura" "/p:OutputPath=bin/Diagnostico/$arquitectura/"
if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación de diagnóstico.' }
dotnet test GastosPersonales.TESTS/GastosPersonales.TESTS.csproj --no-build --no-restore -c $configuracion --logger "trx;LogFileName=dia5-$configuracion-$arquitectura-$ejecucion.trx" --results-directory TestResults -- RunConfiguration.TargetPlatform=$arquitectura MSTest.Parallelize.Workers=4 MSTest.Parallelize.Scope=MethodLevel
```

El identificador único conserva los TRX anteriores. Si falla el comando de pruebas, consulta el archivo recién creado y el registro de VSTest. Para que una ejecución sea comparable con la matriz de aceptación, comprueba también el total descubierto y las omisiones. No reutilices un ejecutable de diagnóstico anterior a los cambios en el código.

### Leer el resultado

Tras ejecutar el bloque anterior, puedes leer los contadores del TRX de esa combinación en la misma consola.

```powershell
$nombre = "dia5-$configuracion-$arquitectura-$ejecucion.trx"
$ruta = Join-Path 'TestResults' $nombre
[xml]$trx = Get-Content -Raw -LiteralPath $ruta
$trx.TestRun.ResultSummary.Counters | Select-Object total, executed, passed, failed, notExecuted
```

La [matriz de referencia](14-PruebasFinales.md) registró **190 casos distintos** en cada combinación y **760 ejecuciones aprobadas** sin omisiones. El [informe de cierre](13-CierreDia5.md) identifica los TRX definitivos con sus huellas SHA-256. Los archivos TRX pueden contener rutas locales y detalles internos. Consérvalos fuera de Git.

### Comprobación manual con datos ficticios

- [ ] Registrar un usuario, cerrar sesión, volver a entrar y recorrer los módulos. Comprobar botones, cancelación y escala de pantalla.
- [ ] Crear dos cuentas a cero. Ingresar S/ 100 en A, gastar S/ 20 y transferir S/ 30 de A a B. Comprobar S/ 50 en A, S/ 30 en B y S/ 80 en total. Editar el gasto a S/ 25 y comprobar el nuevo total de S/ 75.
- [ ] Revisar categorías, métodos, filtros, consumo presupuestado, rechazo de pagos duplicados de servicios y abonos parciales de préstamos. Probar una baja permitida y una bloqueada por dependencias.
- [ ] Crear una copia de prueba, cambiar un importe y restaurar. Verificar la copia preventiva, el cierre de sesión y el saldo anterior al entrar nuevamente.
- [ ] Cambiar la contraseña, crear otra copia y reabrir con la otra arquitectura. Anotar arquitectura, escala de pantalla, acción, resultado esperado y observado.

Para repetir DAS-03 a DAS-06, sigue la [secuencia financiera del Dashboard](14-PruebasFinales.md#dashboard--aceptaciondia5-03). Usa fechas del mes actual y compara saldo, ingresos y gastos al guardar, al cerrar el módulo, al pulsar **Inicio** y al reabrir. Si hay operaciones anteriores, registra primero los valores de partida.

## Respaldos

### Crear y comprobar una copia

1. Cierra otras herramientas que puedan tener abierta la base. Inicia sesión, abre **Configuración** y escribe la contraseña actual.
2. Pulsa **Crear respaldo**. Selecciona un archivo `.db` nuevo. Evita ubicaciones públicas o sincronizadas. La validación rechaza rutas relativas, enlaces detectados, el archivo activo y destinos existentes.
3. Espera el mensaje final. FINANCE copia las páginas a un archivo temporal, verifica estructura, integridad, referencias y controles financieros y publica la copia. El paso siguiente guarda un comprobante local para emergencias. Si la copia se creó pero no pudo acreditarse, repite con un nombre nuevo.
4. Conserva la clave que tenía la cuenta al crear el respaldo, en un lugar protegido y separado. Si esa clave cambia necesitarás la anterior para restaurar esa copia desde Configuración.

**Solo el último respaldo manual acreditado** puede utilizarse desde la recuperación de emergencia. El cambio de contraseña revoca la acreditación. Inicia sesión con la nueva contraseña y crea otra copia. Las copias preventivas automáticas no sustituyen este paso.

## Restauración con sesión abierta

1. Realiza una copia independiente del estado actual. Comprueba que haya espacio para el archivo de trabajo, las posibles copias intermedias, el diario y el respaldo preventivo.
2. En **Configuración**, introduce la contraseña vigente y la de la copia si era diferente. Pulsa **Restaurar respaldo** y selecciona una copia propia y de confianza. Revisa la advertencia. **La restauración reemplaza el conjunto de datos completo.**
3. El programa comprueba el acceso actual y trabaja en un directorio privado temporal. El archivo debe tener entre 100 bytes y 2 GiB. Se rechazan auxiliares junto al origen, esquemas incompatibles y credenciales incorrectas. Solo se migra la copia de trabajo cuando hace falta.
4. Con acceso exclusivo se vuelve a comprobar el titular activo y la sesión. Se conserva la contraseña vigente y se crea una copia preventiva de la base actual. FINANCE transfiere los datos y verifica el resultado.
5. Cuando se cierre la sesión, vuelve a entrar con la contraseña vigente. Concilia cuentas, saldos, deuda, operaciones y vencimientos.

Si falla la comprobación posterior a la transferencia, se intenta recuperar y verificar la copia preventiva. Si la reversión no se confirma, cierra la aplicación y conserva el original, los auxiliares y los respaldos. Solicita revisión antes de repetir el proceso.

Las restauraciones V4 y V5 se ensayaron con datos sintéticos. Las pruebas de migración desde V1 a V3 no acreditan una restauración completa de cada versión mediante el selector de archivos.

## Recuperación de emergencia

Se ofrece antes del acceso si se cumplen las condiciones del [mecanismo de recuperación](../GastosPersonales.DATA/Database/RespaldoSQLite.cs). Requiere la base original presente, el comprobante local y ausencia de auxiliares `-wal`, `-shm` y `-journal`. Se contempla un archivo de cero bytes, determinados errores de corrupción reconocidos por SQLite o un fallo de integridad de V5. Si la base falta y hay comprobante, se bloquea la creación de una nueva.

1. Conserva el mismo perfil de Windows, la ruta original de la base y el archivo `.recuperacion` que se encuentra junto a ella.
2. Si aparece la opción, comprueba que dispones del respaldo manual exacto. Al volver a ese estado perderás los cambios posteriores a la copia. Si no estás seguro, cancela.
3. Elige la copia e introduce el nombre de usuario y la contraseña. El programa comprueba la huella SHA-256 antes de abrir la copia con SQLite, valida el archivo temporal y autentica al titular.
4. El reemplazo conserva el archivo dañado con sufijo `.original-…`. Si la comprobación posterior falla, el programa intenta revertir la sustitución. Tras una recuperación correcta vuelve a iniciar sesión y comprueba los saldos.

Una contraseña olvidada, un archivo ausente o una copia antigua sin acreditación requieren otra evaluación. No provoques daños en una base real. Los ensayos de interrupción controlada no garantizan recuperación ante fallos físicos o cortes eléctricos en todas las fases.

## Problemas frecuentes

| Síntoma | Comprobación recomendada |
|---|---|
| Visual Studio no abre la solución | Comprueba el soporte de `.slnx`, la carga de escritorio .NET y las herramientas de destino 4.8. |
| La compilación no encuentra SQLite | Restaura los paquetes de la solución. Comprueba la carpeta `packages` en la raíz y las rutas indicadas en DATA. Evita copiar bibliotecas de otra versión. |
| Falta `SQLite.Interop.dll` o aparece un error de arquitectura | Conserva la subcarpeta x86 o x64 correcta junto al ejecutable. Ejecuta el diagnóstico desde la carpeta completa. |
| Fallan las pruebas gráficas al cargar el ejecutable | Repite ambos pasos de MSBuild y comprueba la correspondencia entre `bin/Diagnostico`, la arquitectura de VSTest y la solución. |
| El perfil aparece ocupado | Cierra la otra instancia y comprueba permisos de escritura en un disco local fijo. No borres archivos de bloqueo ni diarios. |
| La copia se rechaza | Verifica titular, contraseñas, procedencia, espacio disponible, tamaño y ruta de PRUEBAS. Mantén intactos los archivos auxiliares. |
| El título carece de PRUEBAS | Cierra la sesión y el programa. Revisa el argumento exacto antes de volver a abrirlo. |

## Seguridad y límites de confianza

- **Contraseñas.** [PasswordHasher](../GastosPersonales.CORE/Services/PasswordHasher.cs) usa PBKDF2-HMAC-SHA256, 600.000 iteraciones para altas y cambios, una sal aleatoria de 16 bytes y una salida de 32 bytes. El intervalo admitido al verificar es de 600.000 a 2.000.000. Véase la [referencia de OWASP](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html). La aplicación no recupera la clave original.
- **Almacenamiento.** La base y los respaldos están **sin cifrar**. Los importes, textos, auditorías y verificadores quedan expuestos a quien pueda leer los archivos. Los archivos nuevos publicados restringen el acceso al usuario de Windows. Los permisos de instalaciones preexistentes pueden diferir. Mantén privado el perfil y evalúa el cifrado del volumen y la recuperación de claves.
- **Procedencia.** DPAPI de Windows protege un comprobante que vincula la ruta de la base con la huella del respaldo. La copia ordinaria carece de firma independiente. No abras archivos ajenos aunque la extensión sea correcta.
- **Alcance.** El bloqueo de una instancia por perfil no impide que software externo, procesos del mismo usuario o usuarios privilegiados accedan a los archivos. Persisten riesgos de sustitución de rutas y enlaces físicos. El vaciado de los campos no garantiza que las cadenas hayan desaparecido de la memoria.
- **Dependencias.** El motor verificado con [System.Data.SQLite.Core 1.0.119](https://www.nuget.org/packages/System.Data.SQLite.Core/1.0.119) es anterior a la corrección de CVE-2025-29087 en SQLite 3.49.1. La revisión no identificó llamadas de la aplicación a `concat_ws`. El [registro de SQLite](https://sqlite.org/cves.html) y su [guía sobre archivos no confiables](https://sqlite.org/security.html) orientan la evaluación pendiente del proveedor. [MSTest 4.0.2](https://www.nuget.org/packages/MSTest/4.0.2) pertenece al proyecto de pruebas. Falta una auditoría especializada que incluya las dependencias transitivas.

## Límites de distribución

Las pruebas corresponden al equipo de desarrollo. Sigue pendiente comprobar otro equipo sin herramientas de desarrollo, una instalación nativa de Windows de 32 bits y la recuperación integral fuera del perfil original. Las huellas locales identifican la candidata revisada. No constituyen una firma de distribución. La publicación requiere autorización independiente del propietario.

[Volver al proyecto](../README.md) · [Manual de usuario](08-GuiaDeAcceso.md) · [Informe de cierre](13-CierreDia5.md)
