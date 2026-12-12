# FINANCE · Corrección extraordinaria del CRUD del día 3

## Cierre técnico y administrativo · 12 de diciembre de 2026

El titular aprobó el registro del núcleo financiero, el CRUD y la migración V3 en master. La revisión final abarcó las 58 rutas del día 3 y los cuatro TRX existentes. No se repitieron las ejecuciones para este cierre. Se cotejaron los nombres y resultados con las 94 pruebas anteriores de cada configuración. No se identificaron defectos críticos conocidos que impidieran registrar los cambios.

Las pruebas automatizadas utilizaron datos sintéticos y directorios temporales. La revisión de cierre no abrió ni migró una base personal. Las evidencias TRX quedan fuera de Git y las comprobaciones manuales siguen pendientes.

## Problema y decisión

El primer cierre permitía registrar ingresos, gastos y transferencias, pero una equivocación de importe, fecha o referencias no se podía corregir desde la aplicación. V2 tampoco podía identificar una operación anulada ni probar qué valor sustituyó al anterior. La intervención conserva las tablas históricas mediante una migración aditiva a V3 y utiliza actualizaciones auditadas.

## Matriz inicial y actual

| Módulo | Primer cierre | Ampliación del día 3 |
|---|---|---|
| Cuentas | Alta, lista, saldo, edición parcial y baja incluso con fondos | Búsqueda, detalles, historial, apertura corregible sin operaciones, baja a cero, reactivación y eliminación sin dependencias ni fondos |
| Categorías | Alta, filtro por tipo, edición y baja | Búsqueda, historial, reactivación y eliminación condicionada. El tipo sigue fijo |
| Métodos de pago | Alta, lista, edición y baja | Búsqueda, historial, reactivación y eliminación condicionada. Nombre conservado en los movimientos |
| Ingresos y gastos | Alta e historial con filtros | Edición auditada de importe, descripción, fecha, cuenta, tipo, categoría y método. Anulación definitiva, versiones y consulta por estado |
| Transferencias | Alta e historial | Búsqueda por ID o descripción, filtro de cuenta, fecha y estado, cambio de extremos, fecha, importe o descripción, anulación y auditoría |

## Recorrido y archivos

- CORE extiende los cinco modelos, las cinco interfaces y los cinco servicios. MovimientoValidator y TransferenciaValidator comprueban también los datos de revisión. El titular se toma de la sesión.
- DATA actualiza los cinco repositorios y el inicializador. El proyecto incluye los nuevos ControlCatalogo y RectificacionFinanciera y el recurso SQL incremental.
- WinForms conserva la navegación del contexto. FrmFinanzas ofrece estado, detalle, historial, edición, confirmación y actualización. Program comprueba V3 en el diagnóstico temporal.
- TESTS añade CrudFinancieroTests y MigracionV3Tests. Se adaptan OperacionesDia3Tests, InicializadorBaseDatosTests y ConexionSQLiteTests. Se amplía NavegacionTests.
- SQLite añade [migration_002_to_003.sql](../database/migration_002_to_003.sql) y actualiza [verify.sql](../database/verify.sql). Documentación actualizada en README, CHANGELOG, 01 a 08, 10 y este informe. El cierre del día 2 permanece histórico.

## Reglas y atomicidad

### Catálogos y apertura

La aplicación distingue baja reversible de borrado permanente. Para eliminar se comprueban dentro de la misma transacción los movimientos, transferencias, presupuestos, suscripciones, préstamos, pagos y referencias preservadas por auditoría según la entidad. Una baja conserva el identificador y el historial. Una cuenta requiere saldo cero tanto para baja como para eliminación. Una cuenta heredada inactiva con fondos conserva su saldo y se puede reactivar.

La apertura solo cambia antes de tener dependencias financieras. Si hubo operaciones, incluso anuladas o trasladadas, se mantiene bloqueada. El identificador del catálogo eliminado no se vuelve a asignar por los repositorios de la aplicación. Los cambios de catálogo se conservan en CambioCatalogo, incluso el borrado. El historial de un registro físicamente eliminado no aparece en la grilla de registros actuales.

### Rectificación, anulación y concurrencia

1. El formulario recoge la versión leída y el motivo. El servicio exige sesión y valida los datos.
2. En la transacción de escritura Serializable se comprueban titular, versión, vigencia, apertura, estado y vínculos. Una referencia histórica inactiva puede requerir reactivación. Se impide corregir directamente un PagoSuscripcion.
3. El UPDATE afecta exactamente una operación. El trigger registra el ID, valores previos y posteriores en JSON, versión, motivo, acción, titular y hora UTC. Las revisiones no son operaciones adicionales. Los triggers impiden borrar operaciones y editar o borrar la evidencia mediante SQL ordinario.
4. Se comprueba que existe la revisión, se recorren las cuentas anteriores y nuevas y se coteja cada saldo con la vista. Una excepción antes del commit revierte tanto el cambio como la auditoría. Las versiones evitan que dos ediciones sobre una misma lectura se confirmen.
5. Las operaciones se ordenan por fecha contable y secuencia de alta compartida. Una corrección conserva su secuencia. Las filas V2 sin secuencia se consideran anteriores a las altas V3 del mismo día. Dentro del conjunto heredado se comprueba el escenario de débitos antes de créditos, sin atribuirle valor de cronología real. Si resulta negativo, se rechaza la revisión. Los registros nuevos conservan la restricción contra altas anteriores al último evento vigente.
6. La anulación finaliza la operación y retira su efecto de saldos y flujos. Una transferencia conserva su naturaleza al corregirse. La deuda se calcula por separado. El pago de suscripción utiliza la operación vinculada, sin otra entrada de efectivo.

## Esquema y recuperación

V3 tiene 15 tablas STRICT, 11 índices explícitos, 46 triggers y 5 vistas. La migración no reescribe el historial V1 ni V2. Se verifican copias por salto, catálogo, saldo por cuenta, integridad y FK. La cadena V1 admite únicamente orígenes compatibles sin movimientos. El [modelo](05-BaseDeDatos.md) y el [diccionario](06-DiccionarioDeDatos.md) detallan columnas y limitaciones. El arranque normal puede actualizar una base local. Las verificaciones de esta intervención solo usan entornos sintéticos.

## Resultados

Los cuatro proyectos compilaron con MSBuild de Visual Studio 2026 para .NET Framework 4.8. Las duraciones corresponden al intervalo entre inicio y fin de cada TRX, sin compilación. Se cotejaron por nombre los resultados con final-dia3 de la misma configuración.

| Configuración | Aprobadas | Fallidas | Omitidas | Anteriores / nuevas | Tiempo | Archivo local en TestResults |
|---|---:|---:|---:|---:|---:|---|
| Debug x86 | 121 | 0 | 0 | 94 / 27 | 83,77 s | crud-dia3-Debug-x86.trx |
| Debug x64 | 121 | 0 | 0 | 94 / 27 | 80,31 s | crud-dia3-Debug-x64.trx |
| Release x86 | 121 | 0 | 0 | 94 / 27 | 89,51 s | crud-dia3-Release-x86.trx |
| Release x64 | 121 | 0 | 0 | 94 / 27 | 81,18 s | crud-dia3-Release-x64.trx |

Se completaron 484 ejecuciones de 121 casos distintos. No hubo errores ni advertencias del compilador en la matriz final. En Release x64 MSBuild tuvo que reintentar la escritura de GastosPersonales.DATA.csproj.FileListAbsolute.txt en obj/Release/x64 por acceso denegado y continuó correctamente. No se identificó el proceso causante.

Los nombres históricos, expectativas adaptadas e incidencias preliminares se detallan en [Pruebas](07-Pruebas.md). Los TRX son evidencias locales excluidas de Git. La aprobación de la batería no cuantifica la cobertura de código.

## Comprobación manual pendiente

Utilizar un perfil desechable, sin datos reales. En cada ejemplo usar cuentas nuevas.

1. Abrir una cuenta con S/ 500, gastar S/ 300 y corregir a S/ 80. Deben quedar S/ 420 y una revisión. Rechazar una confirmación debe dejar S/ 200 antes de aceptar el cambio.
2. Con S/ 100 iniciales, ingresar S/ 200 y gastar S/ 250. Intentar anular el ingreso. Deben quedar S/ 50 sin revisión. Repetir con un ingreso posterior y comprobar que se mantiene la protección histórica.
3. Empezar con A en S/ 100 y B en S/ 50. Transferir S/ 40, corregir a S/ 15 y anular. A y B pasan por 60/90, 85/65 y 100/50. Verificar que el historial identifica las dos acciones y el total sigue en S/ 150.
4. Probar los estados, la reactivación, el bloqueo de apertura y la eliminación de un catálogo sin referencias. Revisar escala, foco, filtros, contraste y reentrada tras cerrar sesión.

## Límites y siguiente revisión

- La interfaz de corrección de pagos vinculados queda pendiente para el módulo de suscripciones. No se habilitaron funciones del día 4.
- La revisión visual en el diseñador y el recorrido manual exhaustivo de los cinco módulos continúan pendientes. Las consultas y la reconstrucción se realizan de forma síncrona. Medir la latencia con historiales grandes.
- La auditoría protege operaciones ordinarias. No impide la sustitución del archivo o la alteración del esquema por una persona con privilegios. Proteger también los respaldos. No introducir secretos en motivos ni descripciones.
- La recuperación comprobada es la reversión y el reintento en una base sintética. No se sustituyó ninguna base personal.
- Antes de nuevos informes, excluir filas anuladas y evitar sumar las instantáneas de auditoría. El cierre autorizado corresponde al código fuente y su documentación. No incluye una versión distribuible ni el inicio del día 4.
