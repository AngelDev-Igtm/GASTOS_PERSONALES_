# GASTOS PERSONALES

Aplicación de escritorio en desarrollo para gestionar finanzas personales en soles peruanos. Su objetivo es explicar el saldo de cada cuenta y distinguir ingresos, gastos, transferencias y deuda. Está diseñada para un único usuario local.

## Estado del proyecto

El día 1 entrega una solución compilable, un formulario inicial y un modelo SQLite probado con información sintética. El esquema permite representar presupuestos, suscripciones y préstamos. La autenticación, el registro de operaciones desde la interfaz, el panel de saldos y los reportes corresponden a etapas posteriores.

## Objetivos y características previstas

- Registrar cuentas, ingresos y gastos en céntimos de PEN y consultar el saldo de cada cuenta.
- Separar transferencias propias y amortización de capital de los ingresos y gastos del período.
- Seguir presupuestos, pagos periódicos y deuda por componente.
- Mantener instalación y migración reproducibles con datos sintéticos.

## Arquitectura y estructura

| Ruta | Contenido |
|---|---|
| GASTOS PERSONALES/ | Presentación Windows Forms; referencia CORE y DATA |
| GastosPersonales.CORE/ | Modelos, validaciones y contratos previstos |
| GastosPersonales.DATA/ | Acceso a SQLite; referencia CORE |
| GastosPersonales.TESTS/ | MSTest: casos unitarios, integración y auxiliares |
| database/ | schema.sql, migration_001_to_002.sql, seed.sql, verify.sql y versions/schema_v1.sql |
| docs/ | Diseño, reglas, diccionario y evidencias |
| GASTOS PERSONALES.slnx | Solución de cuatro proyectos |

## Compilar y ejecutar las pruebas

Requiere Windows, MSBuild con soporte SLNX, herramientas de escritorio .NET, targeting pack .NET Framework 4.8 y un SDK .NET con VSTest. La restauración necesita acceso a los paquetes declarados o a una caché que los contenga. El proyecto especifica Visual Studio 2022; para SLNX se propone 17.14. El cierre se ejecutó con Community 2026 18.11.0, MSBuild 18.11 y SDK .NET 11.0.100. Los cuatro proyectos apuntan a .NET Framework 4.8. TESTS utiliza C# 7.3 y MSTest 4.0.2.

Desde una **Developer PowerShell for Visual Studio**, situada en la raíz del repositorio:

```powershell
msbuild "GASTOS PERSONALES.slnx" -restore -p:RestorePackagesConfig=true -t:Rebuild -p:Configuration=Debug
dotnet test GastosPersonales.TESTS/GastosPersonales.TESTS.csproj --no-build --no-restore -c Debug --logger "trx;LogFileName=etapa-tecnica-x64.trx" --results-directory TestResults -- RunConfiguration.TargetPlatform=x64
dotnet test GastosPersonales.TESTS/GastosPersonales.TESTS.csproj --no-build --no-restore -c Debug --logger "trx;LogFileName=etapa-tecnica-x86.trx" --results-directory TestResults -- RunConfiguration.TargetPlatform=x86
```

La compilación restaura System.Data.SQLite.Core 1.0.119.0 para DATA y utiliza ese paquete para desplegar el proveedor en TESTS. Las pruebas crean sus propias bases en memoria y detectaron el motor SQLite 3.46.1. El ejecutable de presentación se genera en `GASTOS PERSONALES/bin/Debug/`.

## Verificación y cronograma

Los TRX de la etapa técnica registran 17 pruebas aprobadas en x64 y las mismas 17 en x86, sin fallos ni omisiones. La carga de SQLite está probada desde TESTS. La conexión desde WinForms, la autenticación y la compilación directa desde Visual Studio 2022 quedan pendientes.

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Planificado |
| 3 | Gestión de cuentas y movimientos desde la interfaz | Planificado |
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
- [Historial de cambios](CHANGELOG.md)

**Autor:** Angel Eloy Marin Diaz.
