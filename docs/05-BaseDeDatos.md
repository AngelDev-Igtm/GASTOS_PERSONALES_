# Base de datos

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

- Base nueva: ejecutar schema.sql una vez y seed.sql para cargar los catálogos. verify.sql permite inspeccionar el resultado.
- Base v1: la migración comprueba versión, FK y ausencia de movimientos, y revierte ante una precondición incumplida. Ejecutarla una sola vez, sin envolver el script en otra transacción; el ejecutor debe interrumpirse ante el primer error. No ejecutar schema.sql sobre una base de procedencia desconocida.
- La referencia de pruebas en versions/schema_v1.sql se reconstruyó en el repositorio. El desarrollador informó de un contraste externo de los 13 objetos históricos.
- El inicializador usa la API de backup de SQLite antes de migrar una V1 admisible, verifica la copia y comunica los fallos. La recuperación operativa de un respaldo sigue pendiente de ensayo controlado.
- Riesgos: verify.sql puede mostrar información financiera. La edición del movimiento que respalda un pago puede variar su importe histórico. La compatibilidad de migración con v1 que ya tenga movimientos requiere una política de asignación a cuentas.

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


El arranque ordinario usa `%LOCALAPPDATA%/GastosPersonales/Data/GastosPersonales.db`. Las pruebas inyectan rutas temporales independientes; el diagnóstico usa su propio directorio sintético. Al reabrir una V2 válida se conserva su contenido.
