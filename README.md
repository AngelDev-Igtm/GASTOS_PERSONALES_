# FINANCE · GASTOS PERSONALES

Aplicación de escritorio en desarrollo para gestionar finanzas personales en soles peruanos. Su objetivo es explicar el saldo de cada cuenta y distinguir ingresos, gastos, transferencias y deuda. Está diseñada para un único usuario local.

## Estado del proyecto

**Cierre administrativo del día 5 · 20 de diciembre de 2026.** El propietario confirmó la aceptación manual y las regresiones del Dashboard en AceptacionDia5-03. Se verificaron 190 casos distintos en cuatro configuraciones, con 760 ejecuciones aprobadas, sin fallos ni omisiones.

Para repetir el ensayo privado abre **Probar-FINANCE.cmd** en `GASTOS PERSONALES/bin/AceptacionDia5-03/x64` o `x86`. Verifica PRUEBAS en el título. El ejecutable sin argumentos utiliza el perfil normal. Sigue el [ensayo con saldos de referencia](docs/15-ManualDeInstalacion.md) y consulta la [última matriz](docs/14-PruebasFinales.md). La auditoría especializada de seguridad sigue pendiente.

**Día 5 · Funcionalidad aceptada.** La interfaz valida las salidas antes de confirmar. Los movimientos, transferencias, préstamos y pagos admiten eliminación física auditada cuando sus dependencias y la evolución del saldo lo permiten. Configuración permite cambiar la contraseña y crear o restaurar copias. Los archivos SQLite contienen información en claro.

Consulta el [estado de la entrega](docs/13-CierreDia5.md), la [matriz de pruebas](docs/14-PruebasFinales.md) y el [manual de instalación y recuperación](docs/15-ManualDeInstalacion.md). Para examinar la candidata usa un perfil aislado. La publicación requiere autorización independiente del propietario.

**Día 4 · Cierre administrativo del 13 de diciembre de 2026.** En esa etapa la aceptación aún estaba pendiente. FINANCE integra autenticación local, cuentas y saldos, categorías, métodos de pago, movimientos con filtros y transferencias propias. El trabajo previo incluye el [CRUD financiero con auditoría y SQLite V3](docs/11-CorreccionCRUD.md). El día 4 incorpora presupuestos mensuales, servicios recurrentes, préstamos recibidos, indicadores de Inicio y diez consultas filtrables. Consulta el [informe técnico y las limitaciones](docs/12-CierreDia4.md).

### Rectificación financiera y SQLite V5

El titular puede corregir o anular movimientos y transferencias con motivo e historial, reactivar referencias y eliminar catálogos sin dependencias. Las cuentas necesitan saldo cero para desactivarse o eliminarse.

**Aviso de actualización.** El arranque normal abre la base local y actualiza las versiones compatibles tras verificar el respaldo. Para probar sin datos reales utiliza MSTest o un perfil de Windows aislado. Las bases nuevas quedan en V5. El inicializador comprueba los saltos incrementales y conserva una copia verificada antes de migrar una base existente en cada etapa. No ejecutes la aplicación normal para ensayar una migración sobre un perfil con información personal. Se conserva el esquema V2 como base reproducible.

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
| database/ | schema.sql, migration_001_to_002.sql, migration_002_to_003.sql, migration_003_to_004.sql, migration_004_to_005.sql, seed.sql, verify.sql y versions/schema_v1.sql |
| docs/ | Diseño, reglas, diccionario y evidencias |
| GASTOS PERSONALES.slnx | Solución de cuatro proyectos |

## Compilar y ejecutar las pruebas

Requiere Windows, MSBuild con soporte SLNX, herramientas de escritorio .NET, targeting pack .NET Framework 4.8 y un SDK .NET con VSTest. La restauración necesita acceso a los paquetes declarados o a una caché que los contenga. El entorno de referencia es Visual Studio Community 2026 18.11.0, MSBuild 18.11 y SDK .NET 11.0.100 en el cierre inicial. La auditoría utilizó el SDK 11.0.101 disponible. Los cuatro proyectos apuntan a .NET Framework 4.8. TESTS utiliza C# 7.3 y MSTest 4.0.2.

Desde una Developer PowerShell de Visual Studio en la raíz, con los paquetes declarados restaurados, ejecuta cada arquitectura por separado. El ejemplo usa x64. Para x86 cambia el valor de `$arquitectura`. La prueba de navegación carga el ejecutable de diagnóstico generado en el segundo paso.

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

El identificador de ejecución evita sobrescribir las evidencias anteriores. Comprueba el resultado global, el total descubierto y las omisiones del TRX. Los archivos de resultados pueden contener rutas locales y permanecen fuera del repositorio.

La compilación utiliza System.Data.SQLite.Core 1.0.119.0 ya restaurado para DATA y despliega el proveedor en TESTS y en presentación. Las pruebas crean sus propias bases en memoria o en directorios temporales y detectaron el motor SQLite 3.46.1. El ejecutable de presentación se genera en `GASTOS PERSONALES/bin/Debug/`.

## Verificación y cronograma

La matriz inicial del día 5 conservó los 163 casos anteriores y añadió 17. Se aprobaron 180 pruebas en cada combinación de Debug y Release para x86 y x64. Las [evidencias y mediciones](docs/14-PruebasFinales.md) detallan los 720 resultados, el fallo del piloto y las limitaciones de rendimiento.

La primera matriz del día 4 conservó los 121 casos del día 3 y añadió 25. La auditoría incorporó otros 11 y conservó los TRX de tandas aprobadas, fallidas e interrumpidas. FIL-01 corrigió el filtro de presupuestos y añadió seis regresiones sobre los 157 casos previos. La matriz posterior a FIL-01 aprobó 163 casos por configuración, con 652 ejecuciones sin fallos ni omisiones. Consulta la [matriz y las limitaciones](docs/12-CierreDia4.md#corrección-final-de-fil-01) y las [mediciones con 10.000 movimientos](docs/07-Pruebas.md#rendimiento-con-10000-movimientos).

El día 5 añadió simulacros sintéticos de recuperación, escrituras entre procesos y mediciones hasta 100.000 movimientos. Quedan pendientes la evaluación en otros equipos y la revisión de los riesgos de almacenamiento y recuperación. La distribución requiere autorización expresa.

El cierre del día 3 se verificó con los cuatro archivos TRX locales de Debug y Release en x86 y x64. Cada configuración aprobó 121 casos, incluidos los 94 del primer cierre y 27 adicionales. En total se aprobaron 484 ejecuciones, sin fallos ni omisiones. Se usaron bases sintéticas temporales.

La prueba gráfica automatizada cubrió la edición y anulación en Movimientos. Al cierre del día 3 quedaban pendientes la revisión del diseñador y el recorrido manual de los cinco módulos, incluidos filtros, foco, contraste y escalado. Véanse las [evidencias](docs/07-Pruebas.md) y la [guía de comprobación](docs/11-CorreccionCRUD.md#comprobación-manual-pendiente).

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Implementado |
| 3 | Núcleo financiero, CRUD, auditoría y SQLite V3 | Cerrado con revisión visual pendiente |
| 4 | Presupuestos, suscripciones, préstamos, Inicio y reportes · SQLite V4 | Cierre administrativo registrado en `master`. Se conservan los límites del calendario heredado |
| 5 | Eliminaciones auditadas, seguridad, configuración, respaldos y SQLite V5 | Cerrado y aceptado por el propietario |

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
- [Intervención del día 5 y lista de aceptación](docs/13-CierreDia5.md)
- [Pruebas de la candidata](docs/14-PruebasFinales.md)
- [Instalación, seguridad, respaldo y recuperación](docs/15-ManualDeInstalacion.md)
- [Historial de cambios](CHANGELOG.md)

**Autor:** Angel Eloy Marin Diaz.
