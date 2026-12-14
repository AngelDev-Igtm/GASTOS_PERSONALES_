# GASTOS PERSONALES

Aplicación de escritorio en desarrollo para gestionar finanzas personales en soles peruanos. Su objetivo es explicar el saldo de cada cuenta y distinguir ingresos, gastos, transferencias y deuda. Está diseñada para un único usuario local.

## Estado del proyecto

**Día 4 · Cierre administrativo del 13 de diciembre de 2026.** El proyecto continúa en desarrollo y la aceptación del propietario sigue pendiente. FINANCE integra autenticación local, cuentas y saldos, categorías, métodos de pago, movimientos con filtros y transferencias propias. El trabajo previo incluye el [CRUD financiero con auditoría y SQLite V3](docs/11-CorreccionCRUD.md). El día 4 incorpora presupuestos mensuales, servicios recurrentes, préstamos recibidos, indicadores de Inicio y diez consultas filtrables. Consulta el [informe técnico y las limitaciones](docs/12-CierreDia4.md).

### Rectificación financiera y SQLite V4

El titular puede corregir o anular movimientos y transferencias con motivo e historial, reactivar referencias y eliminar catálogos sin dependencias. Las cuentas necesitan saldo cero para desactivarse o eliminarse.

**Aviso de actualización.** El arranque normal abre la base local y actualiza las versiones compatibles tras verificar el respaldo. Para probar sin datos reales utiliza MSTest o un perfil de Windows aislado. Las bases nuevas quedan en V4. El inicializador comprueba los saltos incrementales y conserva una copia verificada antes de migrar una base existente en cada etapa. No ejecutes la aplicación normal para ensayar una migración sobre un perfil con información personal. Se conserva el esquema V2 como base reproducible.

## Objetivos y características

- Registrar cuentas, ingresos y gastos en céntimos de PEN y consultar el saldo de cada cuenta.
- Separar transferencias propias y amortización de capital de los ingresos y gastos del período.
- Seguir presupuestos, pagos periódicos y deuda por componente.
- Mantener instalación y migración reproducibles con datos sintéticos.

## Arquitectura y estructura

| Ruta | Contenido |
|---|---|
| GASTOS PERSONALES/ | Presentación Windows Forms; referencia CORE y DATA |
| GastosPersonales.CORE/ | Autenticación, sesión, validaciones y contratos |
| GastosPersonales.DATA/ | Acceso a SQLite; referencia CORE |
| GastosPersonales.TESTS/ | MSTest: casos unitarios, integración y auxiliares |
| database/ | schema.sql, migration_001_to_002.sql, migration_002_to_003.sql, migration_003_to_004.sql, seed.sql, verify.sql y versions/schema_v1.sql |
| docs/ | Diseño, reglas, diccionario y evidencias |
| GASTOS PERSONALES.slnx | Solución de cuatro proyectos |

## Compilar y ejecutar las pruebas

Requiere Windows, MSBuild con soporte SLNX, herramientas de escritorio .NET, targeting pack .NET Framework 4.8 y un SDK .NET con VSTest. La restauración necesita acceso a los paquetes declarados o a una caché que los contenga. El entorno de referencia es Visual Studio Community 2026 18.11.0, MSBuild 18.11 y SDK .NET 11.0.100 en el cierre inicial. La auditoría utilizó el SDK 11.0.101 disponible. Los cuatro proyectos apuntan a .NET Framework 4.8. TESTS utiliza C# 7.3 y MSTest 4.0.2.

Desde una Developer PowerShell de Visual Studio en la raíz, con los paquetes declarados restaurados, ejecuta cada arquitectura por separado. El ejemplo usa x64. Para x86 cambia el valor de `$arquitectura`. La prueba de navegación carga el ejecutable de diagnóstico generado en el segundo paso.

```powershell
$arquitectura = 'x64'
$configuracion = 'Debug'
$ejecucion = [guid]::NewGuid().ToString('N')
$intermedio = "/p:IntermediateOutputPath=obj/$configuracion/dia4/$arquitectura/"
msbuild 'GASTOS PERSONALES.slnx' /t:Rebuild $intermedio "/p:PlatformTarget=$arquitectura" "/p:Configuration=$configuracion"
if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación de la solución.' }
msbuild 'GASTOS PERSONALES/GASTOS PERSONALES.csproj' $intermedio "/p:Configuration=$configuracion" "/p:PlatformTarget=$arquitectura" "/p:OutputPath=bin/Diagnostico/$arquitectura/"
if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación de diagnóstico.' }
dotnet test GastosPersonales.TESTS/GastosPersonales.TESTS.csproj --no-build --no-restore -c $configuracion --logger "trx;LogFileName=dia4-$configuracion-$arquitectura-$ejecucion.trx" --results-directory TestResults -- RunConfiguration.TargetPlatform=$arquitectura
```

El identificador de ejecución evita sobrescribir las evidencias anteriores. Comprueba el resultado global, el total descubierto y las omisiones del TRX. Los archivos de resultados pueden contener rutas locales y permanecen fuera del repositorio.

La compilación utiliza System.Data.SQLite.Core 1.0.119.0 ya restaurado para DATA y despliega el proveedor en TESTS y en presentación. Las pruebas crean sus propias bases en memoria o en directorios temporales y detectaron el motor SQLite 3.46.1. El ejecutable de presentación se genera en `GASTOS PERSONALES/bin/Debug/`.

## Verificación y cronograma

La primera matriz del día 4 conservó los 121 casos del día 3 y añadió 25. La auditoría incorporó otros 11 y conservó los TRX de tandas aprobadas, fallidas e interrumpidas. FIL-01 corrigió el filtro de presupuestos y añadió seis regresiones sobre los 157 casos previos. La matriz posterior a FIL-01 aprobó 163 casos por configuración, con 652 ejecuciones sin fallos ni omisiones. Consulta la [matriz y las limitaciones](docs/12-CierreDia4.md#corrección-final-de-fil-01) y las [mediciones con 10.000 movimientos](docs/07-Pruebas.md#rendimiento-con-10000-movimientos).

Quedan pendientes la revisión de seguridad del almacenamiento, la restauración integral de una copia sintética, la concurrencia entre procesos y las mediciones de memoria y respuesta. También faltan la revisión visual, las pruebas manuales y la aceptación del propietario. La [clasificación de pendientes del día 5](docs/12-CierreDia4.md#pendientes-clasificados-para-el-día-5) sirve para planificar el trabajo. La distribución requiere aprobación expresa.

El cierre del día 3 se verificó con los cuatro archivos TRX locales de Debug y Release en x86 y x64. Cada configuración aprobó 121 casos, incluidos los 94 del primer cierre y 27 adicionales. En total se aprobaron 484 ejecuciones, sin fallos ni omisiones. Se usaron bases sintéticas temporales.

La prueba gráfica automatizada cubrió la edición y anulación en Movimientos. Quedan pendientes la revisión del diseñador y el recorrido manual de los cinco módulos, incluidos filtros, foco, contraste y escalado. Véanse las [evidencias](docs/07-Pruebas.md) y la [guía de comprobación](docs/11-CorreccionCRUD.md#comprobación-manual-pendiente).

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Implementado |
| 3 | Núcleo financiero, CRUD, auditoría y SQLite V3 | Cerrado con revisión visual pendiente |
| 4 | Presupuestos, suscripciones, préstamos, Inicio y reportes · SQLite V4 | Cierre administrativo registrado en `master`. Se conservan los límites del calendario heredado |
| 5 | Siguiente etapa | Sin iniciar. Cualquier publicación requiere aprobación expresa |

## Documentación

- [Análisis y alcance](docs/01-Analisis.md)
- [Requerimientos](docs/02-Requerimientos.md)
- [Reglas de negocio](docs/03-ReglasDeNegocio.md)
- [Arquitectura](docs/04-Arquitectura.md)
- [Base de datos](docs/05-BaseDeDatos.md)
- [Diccionario de datos](docs/06-DiccionarioDeDatos.md)
- [Pruebas y resultados](docs/07-Pruebas.md)
- [Manual de usuario](docs/08-GuiaDeAcceso.md)
- [Cierre técnico del día 2](docs/09-CierreDia2.md)
- [Cierre inicial del día 3](docs/10-CierreDia3.md)
- [Corrección extraordinaria del CRUD](docs/11-CorreccionCRUD.md)
- [Cierre administrativo y auditoría del día 4](docs/12-CierreDia4.md)
- [Historial de cambios](CHANGELOG.md)

**Autor:** Angel Eloy Marin Diaz.
