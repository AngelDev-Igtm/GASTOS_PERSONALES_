# Base de datos

La versión de trabajo es [V5](#ampliación-v5). Se conservan V2 y la ampliación V3 para interpretar la cadena de migraciones. Véase [Ampliación V4](#ampliación-v4).

## Base histórica V2

SQLite conserva las operaciones de un único usuario en una base local. La conexión activa las claves foráneas antes de abrir la transacción. El esquema 2 contiene 12 tablas STRICT, 10 índices explícitos, 17 triggers y 4 vistas. Las restricciones UNIQUE también pueden generar índices internos.

## Relaciones

```mermaid
erDiagram
    Usuario ||--o{ Cuenta : "id_usuario"
    Usuario ||--o{ Movimiento : "id_usuario"
    Categoria ||--o{ Movimiento : "id_categoria, tipo"
    MetodoPago ||--o{ Movimiento : "id_metodo"
    Cuenta ||--o{ Movimiento : "id_cuenta"
    Prestamo ||--o{ PagoPrestamo : "id_prestamo"
    Cuenta ||--o{ PagoPrestamo : "id_cuenta"
    MetodoPago ||--o{ PagoPrestamo : "id_metodo"
    Suscripcion ||--o{ PagoSuscripcion : "id_suscripcion"
    Movimiento ||--o| PagoSuscripcion : "id_movimiento"
    Usuario ||--o{ Prestamo : "id_usuario"
    Cuenta ||--o{ Prestamo : "id_cuenta"
    Usuario ||--o{ Presupuesto : "id_usuario"
    Categoria ||--o{ Presupuesto : "id_categoria"
    Usuario ||--o{ Suscripcion : "id_usuario"
    Categoria ||--o{ Suscripcion : "id_categoria, tipo"
    Cuenta ||--o{ Transferencia : "id_cuenta_origen"
    Cuenta ||--o{ Transferencia : "id_cuenta_destino"
    Configuracion {
        TEXT clave PK
    }
```

Configuracion es un catálogo independiente. Cada relación parte del padre hacia los registros hijos. Un movimiento puede enlazarse con un único pago de suscripción. Movimiento requiere una cuenta por trigger.

| Tabla | Función | Clave primaria | Claves foráneas |
|---|---|---|---|
| Categoria | Catálogo de ingresos y gastos usado por movimientos, presupuestos y suscripciones. | id_categoria | — |
| Configuracion | Parámetros de la aplicación por clave textual. | clave | — |
| Cuenta | Medio donde se conserva dinero; fija titular, apertura y saldo inicial. | id_cuenta | id_usuario → Usuario(id_usuario) |
| MetodoPago | Catálogo de medios utilizados al pagar o cobrar. | id_metodo | — |
| Movimiento | Ingreso o gasto ordinario con fecha, monto y categoría. | id_movimiento | id_usuario → Usuario(id_usuario)<br>id_categoria, tipo → Categoria(id_categoria, tipo)<br>id_metodo → MetodoPago(id_metodo)<br>id_cuenta → Cuenta(id_cuenta) |
| PagoPrestamo | Abono de deuda desglosado en capital, interés y costos. | id_pago_prestamo | id_prestamo → Prestamo(id_prestamo)<br>id_cuenta → Cuenta(id_cuenta)<br>id_metodo → MetodoPago(id_metodo) |
| PagoSuscripcion | Vínculo entre una suscripción, su período y un gasto registrado. | id_pago_suscripcion | id_suscripcion → Suscripcion(id_suscripcion)<br>id_movimiento → Movimiento(id_movimiento) |
| Prestamo | Contrato de préstamo, desembolso y obligaciones pactadas. | id_prestamo | id_usuario → Usuario(id_usuario)<br>id_cuenta → Cuenta(id_cuenta) |
| Presupuesto | Límite por titular, categoría y mes. | id_presupuesto | id_usuario → Usuario(id_usuario)<br>id_categoria → Categoria(id_categoria) |
| Suscripcion | Servicio periódico con frecuencia, precio vigente y estado. | id_suscripcion | id_usuario → Usuario(id_usuario)<br>id_categoria, tipo → Categoria(id_categoria, tipo) |
| Transferencia | Traspaso entre cuentas propias con origen y destino distintos. | id_transferencia | id_cuenta_origen → Cuenta(id_cuenta)<br>id_cuenta_destino → Cuenta(id_cuenta) |
| Usuario | Titular único y campos utilizados para verificar credenciales. | id_usuario | — |

## Decisiones de integridad

Los importes se guardan en céntimos enteros para sumar y comparar sin redondeos binarios. La capa C# deberá convertir desde decimal con una política explícita de redondeo. Los índices de movimientos priorizan titular/fecha, cuenta/fecha, categoría/tipo y método. Los de préstamos y transferencias apoyan los cálculos por cuenta. Las FK restringen el borrado de padres referenciados. El [diccionario](06-DiccionarioDeDatos.md) enumera cada índice, trigger, vista y CHECK.

## Instalación, migración y respaldo

- La base V2 histórica se genera con schema.sql y seed.sql. El inicializador vigente aplica también las extensiones V3, V4 y V5 antes de publicar. El diagnóstico histórico verify.sql cubre las consultas de V4 y no sustituye la verificación adicional de V5.
- Base v1: la migración comprueba versión, FK y ausencia de movimientos, y revierte ante una precondición incumplida. Ejecutarla una sola vez, sin envolver el script en otra transacción; el ejecutor debe interrumpirse ante el primer error. No ejecutar schema.sql sobre una base de procedencia desconocida.
- La referencia de pruebas en versions/schema_v1.sql se reconstruyó en el repositorio. El desarrollador informó de un contraste externo de los 13 objetos históricos.
- El inicializador usa la API de backup de SQLite antes de migrar una V1 admisible, verifica la copia y comunica los fallos. La recuperación operativa de un respaldo sigue pendiente de ensayo controlado.
- Riesgos: verify.sql puede mostrar información financiera. En V2 la edición del movimiento que respalda un pago podía variar su importe histórico. V3 impide esa edición directa. La compatibilidad de migración con v1 que ya tenga movimientos requiere una política de asignación a cuentas.

## Normalización y cardinalidades

Las categorías y los métodos se almacenan una vez y se referencian por identificador. Las líneas de pago se separan del contrato para permitir varios abonos sin repetir las condiciones del préstamo. PagoSuscripcion identifica el período y apunta al movimiento que conserva el importe pagado. La clave compuesta de Categoria permite verificar el tipo junto con el identificador. Los saldos y la deuda pendiente se derivan de las operaciones; el saldo inicial y los términos pactados permanecen como hechos de origen.

En el diagrama, cada hijo tiene un padre en cada relación indicada y un padre puede tener cero o muchos hijos. La relación Movimiento–PagoSuscripcion limita el lado del pago a cero o uno por movimiento. Las dos referencias de Transferencia distinguen el papel de cada cuenta. En Movimiento la obligatoriedad efectiva de cuenta procede de los triggers de inserción y actualización.

## Índices explícitos


| Índice | Tabla y columnas en orden | Uso |
|---|---|---|
| IX_Movimiento_Categoria | `Movimiento(id_categoria, tipo)` | Búsquedas por categoría y tipo. |
| IX_Movimiento_Cuenta | `Movimiento(id_cuenta, fecha)` | Historial cronológico de una cuenta. |
| IX_Movimiento_Metodo | `Movimiento(id_metodo)` | Operaciones por método de pago. |
| IX_Movimiento_Usuario_Fecha | `Movimiento(id_usuario, fecha)` | Historial cronológico del titular. |
| IX_PagoPrestamo_Cuenta | `PagoPrestamo(id_cuenta)` | Abonos que afectan una cuenta. |
| IX_PagoPrestamo_Prestamo | `PagoPrestamo(id_prestamo)` | Acumulados de pago por obligación. |
| IX_Prestamo_Cuenta | `Prestamo(id_cuenta)` | Desembolsos asociados a una cuenta. |
| IX_Presupuesto_Periodo | `Presupuesto(periodo)` | Presupuestos del mes. |
| IX_Transferencia_Destino | `Transferencia(id_cuenta_destino, fecha)` | Entradas por cuenta y fecha. |
| IX_Transferencia_Origen | `Transferencia(id_cuenta_origen, fecha)` | Salidas por cuenta y fecha. |

## Triggers permanentes

| Nombre | Validación |
|---|---|
| TR_Categoria_Tipo | Bloquea el cambio de tipo de categoría. |
| TR_Cuenta_Identidad | Inmoviliza titular, apertura y saldo inicial al existir operaciones. |
| TR_Movimiento_Cuenta_Insert | Exige cuenta del titular abierta en la fecha. |
| TR_Movimiento_Cuenta_Update | Exige cuenta del titular abierta en la fecha. |
| TR_Movimiento_PagoSuscripcion | Protege la compatibilidad del movimiento con una suscripción vinculada. |
| TR_PagoPrestamo_Insert | Comprueba titular, cronología y totales acumulados por cada componente del pago. |
| TR_PagoPrestamo_Update | Comprueba titular, cronología y totales acumulados por cada componente del pago. |
| TR_PagoSuscripcion_Insert | Exige un gasto del mismo usuario y categoría que la suscripción. |
| TR_PagoSuscripcion_Update | Exige un gasto del mismo usuario y categoría que la suscripción. |
| TR_Prestamo_Historial | Conserva titular, cuenta, desembolso y condiciones monetarias tras el primer pago. |
| TR_Prestamo_Insert | Comprueba titular y apertura de la cuenta al desembolsar. |
| TR_Prestamo_Update | Comprueba titular y apertura de la cuenta al desembolsar. |
| TR_Presupuesto_Insert | Exige categoría de gasto. |
| TR_Presupuesto_Update | Exige categoría de gasto. |
| TR_Suscripcion_Historial | Protege titular y categoría al existir historial. |
| TR_Transferencia_Insert | Comprueba titular común y apertura de ambas cuentas. |
| TR_Transferencia_Update | Comprueba titular común y apertura de ambas cuentas. |

## Vistas

- `VW_DeudaPendiente` — Capital, intereses, costos y total pendientes por préstamo.
- `VW_FlujoIngresosGastos` — Movimientos más intereses y costos pagados. Excluye el capital y los traspasos propios.
- `VW_PagosSuscripcion` — Período, fecha e importe del movimiento asociado al pago.
- `VW_SaldoCuenta` — Saldo inicial más movimientos, traspasos netos y desembolsos, menos pagos de préstamos.

## Recuperación prevista

Ante un fallo, detener las escrituras y conservar la base afectada para diagnóstico local. Restaurar el respaldo consistente en un destino separado, habilitar FK en la conexión de revisión y verificar versión, catálogo, integridad estructural e integridad referencial. Comprobar saldos de control antes de decidir la sustitución. El día 1 no incluye un simulacro de recuperación ni copias de datos personales.


El arranque ordinario usa `%LOCALAPPDATA%/GastosPersonales/Data/GastosPersonales.db`. Las pruebas inyectan rutas temporales independientes; el diagnóstico usa su propio directorio sintético. Una V2 compatible se respalda y migra antes del acceso. Una V3 compatible se respalda y migra a V4. Una V4 válida se verifica sin resembrar.

## Ampliación V3

El contrato de V3 se obtiene aplicando [la extensión incremental](../database/migration_002_to_003.sql) al [esquema V2](../database/schema.sql). El inventario resultante es de **15 tablas STRICT, 11 índices explícitos, 46 triggers y 5 vistas**. Las 35 filas iniciales solo corresponden a la instalación nueva.

```mermaid
erDiagram
    Usuario ||--o{ AuditoriaFinanciera : titular
    Movimiento o|--o{ AuditoriaFinanciera : revisiones
    Transferencia o|--o{ AuditoriaFinanciera : revisiones
    Cuenta ||--o{ AuditoriaFinanciera : cuenta_anterior
    Cuenta o|--o{ AuditoriaFinanciera : destino_anterior
    Categoria o|--o{ AuditoriaFinanciera : categoria_anterior
    MetodoPago o|--o{ AuditoriaFinanciera : metodo_anterior
```

Cada revisión pertenece exactamente a un movimiento o una transferencia. OrdenFinanciero identifica una operación mediante la pareja entidad y registro. CambioCatalogo usa una identidad estable, independiente del ID numérico. Estas dos asociaciones son lógicas, sin FK polimórfica. Los documentos JSON son instantáneas deliberadamente redundantes para auditoría. Nunca se suman al calcular saldos.

### Instalación y migraciones

1. Una base nueva se crea en un archivo temporal. Se aplica V2, se comprueba la semilla, se aplican V3 y V4 y solo entonces se publica el archivo. No se expone una instalación intermedia ni se requiere copia de un archivo inexistente.
2. Para una base existente se contrastan DDL, versión, integridad y FK. Se exige journal_mode DELETE para migrar y bloqueo exclusivo. El inicializador usa BackupDatabase, reabre la copia en lectura, comprueba el catálogo, la integridad y las referencias y publica el respaldo con nombre único.
3. V1 exige cero movimientos. La cadena conserva una copia V1, ejecuta la migración histórica y verifica y respalda la V2 resultante. Cada salto tiene su propia transacción. También se respalda V3 antes del último salto. Si un salto falla, se conserva la última versión confirmada.
4. El salto V2 a V3 usa BEGIN IMMEDIATE. El inicializador difiere el COMMIT para comparar el catálogo con la referencia en memoria, ejecutar integrity_check y foreign_key_check y comparar identificadores, tipos e importes de los saldos con los de origen. Ante fallo revierte. El script aislado no gestiona el respaldo externo. El recorrido admitido es el inicializador.
5. Ante un fallo conserva la copia y la base original. Identifica la última versión válida antes de reintentar. Una prueba inyecta un fallo justo antes de verificar V3, comprueba que se conserva V2 y vuelve a migrar con éxito. La sustitución de un archivo personal no forma parte de esta prueba.

### Consultas

VW_SaldoCuenta ignora movimientos y transferencias anulados. VW_FlujoIngresosGastos excluye movimientos anulados y conserva el cálculo de costos financieros. VW_PagosSuscripcion solo enlaza pagos vigentes. VW_DeudaPendiente mantiene el cálculo independiente de deuda. VW_Dependencia incluye referencias actuales y antiguas. [verify.sql](../database/verify.sql) es un diagnóstico en lectura para V4. Su salida puede contener datos locales y debe mantenerse privada.


## Ampliación V4

[La migración incremental V3 a V4](../database/migration_003_to_004.sql) deja **17 tablas STRICT, 12 índices explícitos, 65 triggers, 5 vistas y user_version 4**. Las 35 filas de referencia se conservan. No se crean servicios, contratos ni cobros de ejemplo en la instalación.

```mermaid
erDiagram
    Suscripcion ||--o{ RegistroServicio : conserva
    Movimiento ||--o| RegistroServicio : acredita
    RegistroServicio ||--o| PagoSuscripcion : enlace_vigente
    Usuario ||--o{ RevisionPlan : titular
    Cuenta o|--o{ RevisionPlan : cuenta_previa
    MetodoPago o|--o{ RevisionPlan : metodo_previo
    Prestamo ||--o{ PagoPrestamo : amortiza
```

### Decisiones de integridad

- Un cobro conserva su identidad en RegistroServicio. El índice parcial permite una sola fila vigente por servicio y período. El enlace a PagoSuscripcion tiene una clave foránea diferida. Durante la rectificación se retira el enlace, se revisa el movimiento con auditoría, se actualiza el registro y se repone el enlace antes de confirmar. Eliminar solo el enlace viola la clave al confirmar. Al anular se conserva el movimiento anulado y se libera el período.
- Una V3 conserva el período cobrado. El próximo vencimiento del contrato puede estar vacío. No demuestra las fechas exactas anteriores de cada pago. Se importan las identidades sin inventar esas fechas. Una reversión que dependa de ellas queda bloqueada. La fecha pendiente del contrato se toma como ancla inicial cuando existe. Si falta o coincide con un período ya cubierto, el titular puede completar un vencimiento posterior al último mes pagado. Se exige motivo y se conserva el historial. La opción no permite sustituir el calendario de pagos vigentes con fechas acreditadas.
- RevisionPlan guarda la entidad, identidad lógica y versión, el motivo y las instantáneas de cambio. Una eliminación de planificación requiere evidencia previa en la misma transacción de la aplicación. Las revisiones se conservan sin cascadas. Los vínculos con la entidad variable se verifican por lógica de aplicación y triggers.
- Prestamo y PagoPrestamo mantienen importes positivos o componentes no negativos. La anulación usa un indicador independiente. La deuda y el saldo ignoran anulaciones. Los costos pagados vigentes aparecen sin categoría en el flujo. Los efectos del capital se reconocen una sola vez en la cuenta y la deuda.

### Comprobación y recuperación

El inicializador compara el catálogo con una referencia en memoria y exige integridad y claves foráneas válidas. Para actualizar una V3 existente bloquea el origen, valida su copia y conserva la transacción abierta hasta cotejar también saldos, deuda y pagos vinculados antes y después. Si falla, revierte el salto. El script por sí solo no prepara copias externas.

Ante una incidencia, detén las escrituras y conserva tanto el original como los respaldos en su ubicación protegida. Comprueba en un entorno separado la versión, integridad, referencias y saldos de una copia autorizada antes de considerar una restauración. La prueba del día 4 utiliza un archivo temporal sintético, provoca un fallo, verifica V3 y repite el salto. No certifica una restauración de producción.

### Controles de recepción de V4

La comprobación de integridad física y de FK se complementa con consultas de negocio antes de confirmar el salto y al volver a abrir V4. Se revisan el tipo entero de saldos y de la deuda total, los importes no negativos, la correspondencia entre movimiento, servicio y enlace en ambos sentidos, la ausencia de pagos vigentes de préstamos anulados y la cantidad de revisiones para cada registro actual de planificación. Una anomalía impide aceptar la base. La comprobación no repara datos ni verifica la autenticidad criptográfica del historial.

Una prueba genera una V3 temporal donde cada componente cabe por separado en SQLite INTEGER pero la suma pasa a REAL. Se comprueba que el inicializador conserva la versión 3 y sus importes. Otra prueba reproduce el caso en V4 y exige el rechazo tanto al reabrir como al consultar. La definición de la migración se mantiene intacta en esta revisión.

## Ampliación V5

La [migración V4 a V5](../database/migration_004_to_005.sql) resuelve una incompatibilidad. V4 vinculaba la auditoría de movimientos y transferencias a la propia fila operativa y prohibía retirar esa fila. Eliminar solo el bloqueo habría roto las referencias o el historial. V5 conserva el historial mediante dos tablas nuevas y exige que toda baja financiera pase por el registro independiente.

| Elemento | V4 | V5 |
|---|---:|---:|
| Tablas STRICT de aplicación | 17 | 19 |
| Índices explícitos | 12 | 12 |
| Triggers | 65 | 82 |
| Vistas | 5 | 7 |
| Filas de referencia iniciales | 35 | 35 |

```mermaid
erDiagram
    Usuario ||--o{ BajaFinanciera : solicita
    IdentidadFinanciera ||--o{ AuditoriaFinanciera : identifica
    IdentidadFinanciera ||--o| Movimiento : reserva
    IdentidadFinanciera ||--o| Transferencia : reserva
    Usuario ||--o{ AuditoriaFinanciera : revisa
    Suscripcion ||--o{ RegistroServicio : conserva
    Movimiento ||--o| RegistroServicio : financia
    Prestamo ||--o{ PagoPrestamo : recibe
```

La reserva entre identidad y operación es lógica y se controla con triggers. Cada identidad admite exactamente uno de los dos identificadores. La FK de cada revisión apunta a su columna única en IdentidadFinanciera. El resto de FK históricas del catálogo permanece. La pareja entidad y registro de BajaFinanciera identifica una imagen histórica y no depende de una fila operativa que desaparecerá.

1. El inicializador valida la versión de origen, el catálogo, la integridad y las referencias. Crea y verifica un respaldo por salto de una base existente. Las instalaciones nuevas parten del esquema V2 y la semilla y avanzan hasta V5 antes de publicarse. V1 exige ausencia de movimientos.
2. El script exige V4 y claves foráneas activas dentro de una transacción inmediata. Copia los identificadores y reconstruye las referencias de AuditoriaFinanciera. La vista de dependencias se mantiene durante el renombrado para que siga resolviendo el trigger de apertura.
3. Antes del COMMIT se comparan saldos, deuda y pagos con los del origen. Se verifican el DDL de referencia, integridad, FK, importes y correspondencia de identidades. Un fallo inducido en V5 revierte el salto a V4. En una cadena de varios saltos la reversión afecta al último salto, con las copias anteriores disponibles.
4. La eliminación compara versión e imagen, conserva la baja y retira la operación bajo el mismo bloqueo. La capa DATA verifica el saldo histórico antes de confirmar. Una escritura SQL externa puede omitir controles de negocio de C#. No se admite editar el archivo manualmente.

Los registros financieros eliminados dejan de intervenir en saldos e informes. Los datos archivados siguen ocupando espacio y pueden contener información sensible. No se ofrece borrado seguro del dispositivo. La vuelta a un motor antiguo requiere trabajar con una copia anterior y el software compatible. Restaurar con la candidata vuelve a elevar el esquema admitido a V5.
