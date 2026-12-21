<h1 align="center">FINANCE</h1>

<p align="center"><strong>Finanzas personales en soles peruanos para Windows</strong><br>
Consulta tus saldos, registra tus gastos y distingue el dinero ganado del capital que debes devolver.</p>

<p align="center">
  <img src="docs/images/estado.svg" alt="C# 7.3 · .NET Framework 4.8 · Windows Forms · SQLite con esquema V5 · Aceptación funcional aprobada">
</p>

<p align="center">
  <a href="docs/08-GuiaDeAcceso.md"><strong>Manual de usuario</strong></a> ·
  <a href="docs/15-ManualDeInstalacion.md">Instalación y pruebas</a> ·
  <a href="docs/13-CierreDia5.md">Aceptación funcional</a>
</p>

![Inicio de FINANCE con S/ 1,090 de saldo, S/ 690 de balance mensual y S/ 440 de deuda en un perfil ficticio](docs/images/inicio.png)

**¿Por qué tengo S/ 1,090 si este mes solo gané S/ 1,000?** En el ejemplo de la pantalla, después de gastar S/ 310 quedaron S/ 690 del ingreso. También se recibieron S/ 500 de un préstamo y se devolvieron S/ 100 de capital. Los S/ 400 de capital aún por devolver explican la diferencia. [Seguir el ejemplo paso a paso](docs/08-GuiaDeAcceso.md#un-mes-en-dos-cuentas).

## Índice

[El proyecto](#el-proyecto) · [Módulos](#módulos) · [Primeros pasos](#primeros-pasos) · [Arquitectura](#arquitectura) · [Datos](#datos) · [Pruebas](#compilar-y-ejecutar-las-pruebas) · [Documentación](#documentación) · [Límites](#límites-y-mejoras) · [Autor](#autor)

## El proyecto

**El problema.** Al llevar las cuentas en listas separadas es fácil contar un retiro de efectivo como gasto, duplicar un pago recurrente o confundir el desembolso de un préstamo con dinero ganado. Los totales pueden cuadrar en una cuenta y resultar engañosos al sumar todas.

**La solución.** FINANCE es una aplicación de escritorio con almacenamiento local. Distingue los tipos de operación, calcula los saldos desde el historial y permite contrastar cada resultado con sus movimientos y reportes.

**Objetivo general.** Ayudar a una persona a entender cuánto dinero tiene, cómo ha cambiado durante el mes y qué obligaciones le quedan por pagar.

**Objetivos específicos**

- Conciliar el efectivo, las cuentas bancarias y las billeteras sin duplicar transferencias.
- Comparar el gasto por categoría con los límites mensuales y revisar los próximos vencimientos.
- Separar capital, intereses y otros costos al pagar una deuda.
- Corregir registros con trazabilidad y recuperar datos desde una copia propia verificada.

**Público y alcance.** Pensado para quien administra sus propias finanzas en PEN y registra sus operaciones manualmente. Admite un titular por base local. Quedan fuera el acceso multiusuario, la sincronización bancaria y la contabilidad empresarial.

## Módulos

| Para qué sirve | Dónde hacerlo |
|---|---|
| Revisar saldos, balance, deuda, actividad y gráficos | [Inicio](docs/08-GuiaDeAcceso.md#inicio) |
| Definir dónde está el dinero, cómo se paga y a qué corresponde cada operación | [Cuentas](docs/08-GuiaDeAcceso.md#cuentas), [Categorías y métodos de pago](docs/08-GuiaDeAcceso.md#categorías-y-métodos-de-pago) |
| Registrar ingresos y gastos, consultar el historial y corregir importes | [Movimientos](docs/08-GuiaDeAcceso.md#movimientos) |
| Mover fondos entre cuentas propias sin afectar el resultado del mes | [Transferencias](docs/08-GuiaDeAcceso.md#transferencias) |
| Comparar el consumo con un límite por categoría y mes | [Presupuestos](docs/08-GuiaDeAcceso.md#presupuestos) |
| Controlar vencimientos y registrar un pago por período | [Suscripciones](docs/08-GuiaDeAcceso.md#suscripciones) |
| Seguir los desembolsos, los abonos y la deuda pendiente | [Préstamos](docs/08-GuiaDeAcceso.md#préstamos) |
| Conciliar cifras con diez consultas y filtros | [Reportes](docs/08-GuiaDeAcceso.md#reportes) |
| Cambiar la contraseña y crear o restaurar copias | [Configuración](docs/08-GuiaDeAcceso.md#configuración) |

| Corregir un gasto | Consultar el mes |
|:---:|:---:|
| [![Edición de un gasto de alimentación en Movimientos](docs/images/movimientos.png)](docs/images/movimientos.png) | [![Reporte con el desglose y los totales de diciembre](docs/images/reportes.png)](docs/images/reportes.png) |

Las capturas proceden de los formularios reales de Windows Forms con datos sintéticos. Selecciona una imagen para ampliarla.

## Primeros pasos

1. **Si tienes acceso al código**, abre la [solución](GASTOS%20PERSONALES.slnx) en Visual Studio 2026 con las herramientas de escritorio de .NET y .NET Framework 4.8. [Restaura y compila los cuatro proyectos](docs/15-ManualDeInstalacion.md#compilar-en-visual-studio).
2. **Si ya tienes la carpeta de ejecución**, abre PowerShell en la carpeta del ejecutable y usa `& '.\GASTOS PERSONALES.exe' --pruebas`. Comprueba **PRUEBAS** en el título. El [manual de instalación](docs/15-ManualDeInstalacion.md#modo-de-pruebas) explica las rutas.
3. [Crea tu usuario de ensayo](docs/08-GuiaDeAcceso.md#registro-e-inicio-de-sesión) y registra dos cuentas con saldo inicial cero. Las imágenes del manual son ejemplos. La instalación nueva empieza sin operaciones.

> [!IMPORTANT]
> Sin argumentos, FINANCE abre el perfil normal y puede migrar su base antes del acceso. SQLite y los respaldos se almacenan sin cifrado. Usa exclusivamente datos ficticios para aprender.

## Arquitectura

La presentación conecta los servicios con los repositorios. El núcleo define los contratos que implementa DATA. Las flechas continuas indican referencias directas entre proyectos y la discontinua identifica el almacenamiento.

```mermaid
flowchart LR
    UI["GASTOS PERSONALES · Windows Forms"]
    CORE["CORE · Servicios y contratos"]
    DATA["DATA · Repositorios"]
    TESTS["TESTS · MSTest"]
    DB[("SQLite · Esquema V5")]
    UI --> CORE
    UI --> DATA
    DATA --> CORE
    TESTS --> CORE
    TESTS --> DATA
    DATA -.-> DB
```

| Proyecto | Responsabilidad | Referencias de proyecto |
|---|---|---|
| [GASTOS PERSONALES](GASTOS%20PERSONALES/) | Arranque, sesión, navegación y formularios | CORE y DATA |
| [GastosPersonales.CORE](GastosPersonales.CORE/) | Modelos, contratos, validaciones, autenticación y reglas financieras | Ninguna |
| [GastosPersonales.DATA](GastosPersonales.DATA/) | Persistencia, transacciones, migraciones y recuperación | CORE |
| [GastosPersonales.TESTS](GastosPersonales.TESTS/) | Pruebas unitarias, de integración, concurrencia y navegación | CORE y DATA |

Las pruebas gráficas [cargan el ejecutable de diagnóstico](GastosPersonales.TESTS/IntegrationTests/NavegacionTests.cs) durante la ejecución. La solución utiliza C# 7.3 sobre .NET Framework 4.8, Windows Forms, System.Data.SQLite.Core 1.0.119.0 y MSTest 4.0.2.

## Datos

El [inicializador](GastosPersonales.DATA/Database/InicializadorBaseDatos.cs) instala la base V2 y su semilla, aplica las migraciones incrementales y verifica el resultado. **V5 es la versión del esquema**. Las compilaciones verificadas cargaron el motor SQLite 3.46.1.

| Tablas STRICT | Índices explícitos | Triggers | Vistas | Filas de referencia |
|---:|---:|---:|---:|---:|
| 19 | 12 | 82 | 7 | 35 |

Los importes se procesan con `decimal` en C# y se guardan en céntimos enteros. Las transferencias afectan a dos cuentas en una sola operación. La [migración a V5](database/migration_004_to_005.sql) conserva la identidad y la evidencia de las bajas financieras aunque la fila deje de aparecer en el listado operativo.

## Compilar y ejecutar las pruebas

[Comandos reproducibles para x86 y x64](docs/15-ManualDeInstalacion.md#compilar-y-ejecutar-las-pruebas) · [Resultados y mediciones](docs/14-PruebasFinales.md) · [Informe de aceptación](docs/13-CierreDia5.md)

| Configuración | x86 | x64 |
|---|---:|---:|
| Debug | 190 de 190 | 190 de 190 |
| Release | 190 de 190 | 190 de 190 |

**190 casos distintos y 760 ejecuciones aprobadas**, sin fallos ni omisiones en la matriz final. El propietario confirmó por separado las pruebas manuales y las regresiones del panel de Inicio. El [informe del día 2](docs/09-CierreDia2.md) identifica las evidencias históricas por nombre. Los archivos TRX se conservan localmente, fuera del repositorio.

## Documentación

| Tema | Lecturas |
|---|---|
| Uso e instalación | [Manual de usuario](docs/08-GuiaDeAcceso.md) · [Instalación, pruebas y recuperación](docs/15-ManualDeInstalacion.md) |
| Análisis | [Problema y alcance](docs/01-Analisis.md) · [Requerimientos](docs/02-Requerimientos.md) · [Reglas de negocio](docs/03-ReglasDeNegocio.md) |
| Diseño | [Arquitectura](docs/04-Arquitectura.md) · [Base de datos](docs/05-BaseDeDatos.md) · [Diccionario de datos](docs/06-DiccionarioDeDatos.md) · [Scripts SQL](database/) |
| Calidad | [Estrategia y pruebas históricas](docs/07-Pruebas.md) · [Matriz final](docs/14-PruebasFinales.md) · [Cierre y riesgos](docs/13-CierreDia5.md) |
| Evolución | [Acceso](docs/09-CierreDia2.md) · [Núcleo financiero](docs/10-CierreDia3.md) · [Correcciones del CRUD](docs/11-CorreccionCRUD.md) · [Planificación](docs/12-CierreDia4.md) · [Historial de cambios](CHANGELOG.md) |

## Límites y mejoras

- **Seguridad.** La contraseña controla el acceso a la aplicación. Quedan pendientes la auditoría especializada, la revisión del proveedor SQLite y la evaluación de cifrado y gestión de claves.
- **Recuperación.** El mecanismo de emergencia depende del perfil de Windows y del último respaldo acreditado. Falta evaluar la recuperación en otro equipo y ante fallos físicos.
- **Rendimiento.** Conviene medir el coste de actualizar Inicio después de cada escritura con historiales extensos.
- **Distribución.** Este portafolio presenta el código y la documentación de FINANCE. La aceptación funcional corresponde a compilaciones privadas. No hay instalador, descarga oficial ni publicación `v1.0.0`.

## Autor

**Angel Eloy Marin Díaz**<br>
Estudiante de Ingeniería de Sistemas Computacionales<br>
[GitHub · AngelDev-Igtm](https://github.com/AngelDev-Igtm)
