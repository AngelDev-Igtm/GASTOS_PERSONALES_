# GASTOS PERSONALES

Aplicación de escritorio en desarrollo para gestionar finanzas personales en soles peruanos. Su objetivo es explicar el saldo de cada cuenta y distinguir ingresos, gastos, transferencias y deuda. Está diseñada para un único usuario local.

## Estado del proyecto

**Día 3 cerrado el 12 de diciembre de 2026.** FINANCE integra autenticación local, cuentas y saldos, categorías, métodos de pago, movimientos con filtros y transferencias propias. El cierre incluye el [CRUD financiero con auditoría y SQLite V3](docs/11-CorreccionCRUD.md). Los indicadores financieros de Inicio siguen pendientes.

### Rectificación financiera y SQLite V3

El titular puede corregir o anular movimientos y transferencias con motivo e historial, reactivar referencias y eliminar catálogos sin dependencias. Las cuentas necesitan saldo cero para desactivarse o eliminarse.

**Aviso de actualización.** El arranque normal abre la base local y actualiza las versiones compatibles tras verificar el respaldo. Para probar sin datos reales utiliza MSTest o un perfil de Windows aislado. Las bases nuevas se publican en V3. Se conserva el esquema V2 como base reproducible.

## Objetivos y características previstas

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
| database/ | schema.sql, migration_001_to_002.sql, migration_002_to_003.sql, seed.sql, verify.sql y versions/schema_v1.sql |
| docs/ | Diseño, reglas, diccionario y evidencias |
| GASTOS PERSONALES.slnx | Solución de cuatro proyectos |

## Compilar y ejecutar las pruebas

Requiere Windows, MSBuild con soporte SLNX, herramientas de escritorio .NET, targeting pack .NET Framework 4.8 y un SDK .NET con VSTest. La restauración necesita acceso a los paquetes declarados o a una caché que los contenga. El proyecto especifica Visual Studio 2022; para SLNX se propone 17.14. El cierre se ejecutó con Community 2026 18.11.0, MSBuild 18.11 y SDK .NET 11.0.100. Los cuatro proyectos apuntan a .NET Framework 4.8. TESTS utiliza C# 7.3 y MSTest 4.0.2.

Desde una Developer PowerShell de Visual Studio en la raíz, con los paquetes declarados restaurados, ejecuta cada arquitectura por separado. El ejemplo usa x64. Para x86 cambia el valor de `$arquitectura`. La prueba de navegación carga el ejecutable de diagnóstico generado en el segundo paso.

```powershell
$arquitectura = 'x64'
$configuracion = 'Debug'
msbuild 'GASTOS PERSONALES.slnx' /t:Rebuild "/p:PlatformTarget=$arquitectura" "/p:Configuration=$configuracion"
msbuild 'GASTOS PERSONALES/GASTOS PERSONALES.csproj' "/p:Configuration=$configuracion" "/p:PlatformTarget=$arquitectura" "/p:OutputPath=bin/Diagnostico/$arquitectura/"
dotnet test GastosPersonales.TESTS/GastosPersonales.TESTS.csproj --no-build --no-restore -c $configuracion --logger "trx;LogFileName=verificacion-local-$configuracion-$arquitectura.trx" --results-directory TestResults -- RunConfiguration.TargetPlatform=$arquitectura
```

La compilación utiliza System.Data.SQLite.Core 1.0.119.0 ya restaurado para DATA y despliega el proveedor en TESTS y en presentación. Las pruebas crean sus propias bases en memoria o en directorios temporales y detectaron el motor SQLite 3.46.1. El ejecutable de presentación se genera en `GASTOS PERSONALES/bin/Debug/`.

## Verificación y cronograma

El cierre del día 3 se verificó con los cuatro archivos TRX locales de Debug y Release en x86 y x64. Cada configuración aprobó 121 casos, incluidos los 94 del primer cierre y 27 adicionales. En total se aprobaron 484 ejecuciones, sin fallos ni omisiones. Se usaron bases sintéticas temporales.

La prueba gráfica automatizada cubrió la edición y anulación en Movimientos. Quedan pendientes la revisión del diseñador y el recorrido manual de los cinco módulos, incluidos filtros, foco, contraste y escalado. Véanse las [evidencias](docs/07-Pruebas.md) y la [guía de comprobación](docs/11-CorreccionCRUD.md#comprobación-manual-pendiente).

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Implementado |
| 3 | Núcleo financiero, CRUD, auditoría y SQLite V3 | Cerrado con revisión visual pendiente |
| 4 | Panel de saldos, suscripciones, créditos y reportes según avance | Planificado |
| 5 | Ampliación de pruebas, documentación y publicación | Planificado |

## Documentación

- [Análisis y alcance](docs/01-Analisis.md)
- [Requerimientos](docs/02-Requerimientos.md)
- [Reglas de negocio](docs/03-ReglasDeNegocio.md)
- [Arquitectura](docs/04-Arquitectura.md)
- [Base de datos](docs/05-BaseDeDatos.md)
- [Diccionario de datos](docs/06-DiccionarioDeDatos.md)
- [Pruebas y resultados](docs/07-Pruebas.md)
- [Guía de acceso](docs/08-GuiaDeAcceso.md)
- [Cierre técnico del día 2](docs/09-CierreDia2.md)
- [Cierre inicial del día 3](docs/10-CierreDia3.md)
- [Corrección extraordinaria del CRUD](docs/11-CorreccionCRUD.md)
- [Historial de cambios](CHANGELOG.md)

**Autor:** Angel Eloy Marin Diaz.
