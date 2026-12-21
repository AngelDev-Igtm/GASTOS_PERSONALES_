# Diccionario de datos · esquemas 2 a 5

El modelo vigente conserva los campos de V2 y añade [las definiciones V3](#extensión-v3), [las de V4](#extensión-v4) y [las de V5](#extensión-v5).

Fuente: [schema.sql](../database/schema.sql). Las columnas monetarias representan céntimos de PEN. «Sin definir» indica que no hay cláusula DEFAULT. Una INTEGER PRIMARY KEY obtiene su identificador de SQLite si se omite al insertar. Todas las tablas son STRICT. La columna «Admite NULL» expresa la nulabilidad del valor almacenado. Los ejemplos son sintéticos e ilustran campos individuales. El hash, el salt y las iteraciones de ejemplo sirven únicamente para describir el esquema.

## Categoria

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_categoria` | INTEGER | Identificador de Categoria. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `nombre` | TEXT | Nombre visible en el catálogo o la cuenta. | No | Sin definir | — | — | `NOT NULL COLLATE NOCASE CHECK (length(trim(nombre)) BETWEEN 1 AND 80)` | `Ejemplo local` |
| `tipo` | TEXT | Clasificación de la entidad. | No | Sin definir | — | — | `NOT NULL CHECK (tipo IN ('INGRESO', 'GASTO'))` | `GASTO` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |
| `estado` | INTEGER | Estado de uso del registro. | No | 1 | — | — | `NOT NULL DEFAULT 1 CHECK (estado IN (0, 1))` | `1` |

Restricciones de tabla:

- `UNIQUE (nombre, tipo)`
- `UNIQUE (id_categoria, tipo)`

## Configuracion

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `clave` | TEXT | Nombre del parámetro local. | No | Sin definir | Sí | — | `PRIMARY KEY NOT NULL` | `moneda` |
| `valor` | TEXT | Valor textual del parámetro. | No | Sin definir | — | — | `NOT NULL` | `PEN` |

## Cuenta

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_cuenta` | INTEGER | Identificador de Cuenta. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_usuario` | INTEGER | Referencia a Usuario.id_usuario. | No | Sin definir | — | Usuario.id_usuario | `NOT NULL` | `1` |
| `nombre` | TEXT | Nombre visible en el catálogo o la cuenta. | No | Sin definir | — | — | `NOT NULL COLLATE NOCASE CHECK (length(trim(nombre)) BETWEEN 1 AND 80)` | `Ejemplo local` |
| `tipo` | TEXT | Clasificación de la entidad. | No | Sin definir | — | — | `NOT NULL CHECK (tipo IN ('EFECTIVO', 'BANCARIA', 'BILLETERA'))` | `EFECTIVO` |
| `saldo_inicial_centimos` | INTEGER | Saldo de apertura en céntimos. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (saldo_inicial_centimos >= 0)` | `10000` |
| `fecha_apertura` | TEXT | Primer día admitido para operar con la cuenta. | No | Sin definir | — | — | `NOT NULL CHECK ( length(fecha_apertura) = 10 AND date(fecha_apertura, '+0 days') IS NOT NULL AND date(fecha_apertura, '+0 days') = fecha_apertura )` | `2026-01-01` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |
| `estado` | INTEGER | Estado de uso del registro. | No | 1 | — | — | `NOT NULL DEFAULT 1 CHECK (estado IN (0, 1))` | `1` |

Restricciones de tabla:

- `UNIQUE (id_usuario, nombre)`
- `FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario) ON DELETE RESTRICT`

## MetodoPago

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_metodo` | INTEGER | Identificador de MetodoPago. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `nombre` | TEXT | Nombre visible en el catálogo o la cuenta. | No | Sin definir | — | — | `NOT NULL COLLATE NOCASE UNIQUE CHECK (length(trim(nombre)) BETWEEN 1 AND 80)` | `Ejemplo local` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |
| `estado` | INTEGER | Estado de uso del registro. | No | 1 | — | — | `NOT NULL DEFAULT 1 CHECK (estado IN (0, 1))` | `1` |

## Movimiento

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_movimiento` | INTEGER | Identificador de Movimiento. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_usuario` | INTEGER | Referencia a Usuario.id_usuario. | No | Sin definir | — | Usuario.id_usuario | `NOT NULL` | `1` |
| `id_categoria` | INTEGER | Referencia a Categoria.id_categoria. | No | Sin definir | — | Categoria.id_categoria | `NOT NULL` | `1` |
| `id_metodo` | INTEGER | Referencia a MetodoPago.id_metodo. | No | Sin definir | — | MetodoPago.id_metodo | `NOT NULL` | `1` |
| `tipo` | TEXT | Clasificación de la entidad. | No | Sin definir | — | Categoria.tipo | `NOT NULL CHECK (tipo IN ('INGRESO', 'GASTO'))` | `GASTO` |
| `monto_centimos` | INTEGER | Importe de la operación en céntimos. | No | Sin definir | — | — | `NOT NULL CHECK (monto_centimos > 0)` | `150` |
| `fecha` | TEXT | Día de la operación. | No | Sin definir | — | — | `NOT NULL CHECK ( length(fecha) = 10 AND date(fecha, '+0 days') IS NOT NULL AND date(fecha, '+0 days') = fecha )` | `2026-01-03` |
| `descripcion` | TEXT | Detalle descriptivo. | No | Sin definir | — | — | `NOT NULL CHECK (length(trim(descripcion)) BETWEEN 1 AND 250)` | `Registro de ejemplo` |
| `fecha_registro` | TEXT | Instante de creación del movimiento. | No | CURRENT_TIMESTAMP | — | — | `NOT NULL DEFAULT CURRENT_TIMESTAMP` | `2026-01-03 12:00:00` |
| `fecha_modificacion` | TEXT | Instante de la última edición declarado por la aplicación. | Sí | Sin definir | — | — | — | `NULL` |
| `id_cuenta` | INTEGER | Referencia a Cuenta.id_cuenta. | Sí | Sin definir | — | Cuenta.id_cuenta | `REFERENCES Cuenta(id_cuenta) ON DELETE RESTRICT` | `1` |

Restricciones de tabla:

- `FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario) ON DELETE RESTRICT`
- `FOREIGN KEY (id_categoria, tipo) REFERENCES Categoria(id_categoria, tipo) ON DELETE RESTRICT`
- `FOREIGN KEY (id_metodo) REFERENCES MetodoPago(id_metodo) ON DELETE RESTRICT`

El DDL admite NULL en `id_cuenta`. Los triggers de alta y edición exigen una cuenta válida.

## PagoPrestamo

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_pago_prestamo` | INTEGER | Identificador de PagoPrestamo. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_prestamo` | INTEGER | Referencia a Prestamo.id_prestamo. | No | Sin definir | — | Prestamo.id_prestamo | `NOT NULL` | `1` |
| `id_cuenta` | INTEGER | Referencia a Cuenta.id_cuenta. | No | Sin definir | — | Cuenta.id_cuenta | `NOT NULL` | `1` |
| `id_metodo` | INTEGER | Referencia a MetodoPago.id_metodo. | No | Sin definir | — | MetodoPago.id_metodo | `NOT NULL` | `1` |
| `fecha_pago` | TEXT | Día del abono. | No | Sin definir | — | — | `NOT NULL CHECK ( length(fecha_pago) = 10 AND date(fecha_pago, '+0 days') IS NOT NULL AND date(fecha_pago, '+0 days') = fecha_pago )` | `2026-01-03` |
| `capital_pagado_centimos` | INTEGER | Parte del pago que amortiza capital. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (capital_pagado_centimos >= 0)` | `400` |
| `interes_pagado_centimos` | INTEGER | Intereses satisfechos con el abono. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (interes_pagado_centimos >= 0)` | `30` |
| `otros_costos_centimos` | INTEGER | Otros costos financieros en céntimos. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (otros_costos_centimos >= 0)` | `10` |
| `observacion` | TEXT | Nota opcional del pago. | Sí | Sin definir | — | — | — | `Pago simulado` |

Restricciones de tabla:

- `CHECK ( capital_pagado_centimos + interes_pagado_centimos + otros_costos_centimos > 0 )`
- `FOREIGN KEY (id_prestamo) REFERENCES Prestamo(id_prestamo) ON DELETE RESTRICT`
- `FOREIGN KEY (id_cuenta) REFERENCES Cuenta(id_cuenta) ON DELETE RESTRICT`
- `FOREIGN KEY (id_metodo) REFERENCES MetodoPago(id_metodo) ON DELETE RESTRICT`

## PagoSuscripcion

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_pago_suscripcion` | INTEGER | Identificador de PagoSuscripcion. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_suscripcion` | INTEGER | Referencia a Suscripcion.id_suscripcion. | No | Sin definir | — | Suscripcion.id_suscripcion | `NOT NULL` | `1` |
| `id_movimiento` | INTEGER | Referencia a Movimiento.id_movimiento. | No | Sin definir | — | Movimiento.id_movimiento | `NOT NULL UNIQUE` | `1` |
| `periodo` | TEXT | Mes de imputación con formato AAAA-MM. | No | Sin definir | — | — | `NOT NULL CHECK ( length(periodo) = 7 AND date(periodo \|\| '-01', '+0 days') IS NOT NULL AND strftime('%Y-%m', periodo \|\| '-01') = periodo )` | `2026-01` |
| `observacion` | TEXT | Nota opcional del pago. | Sí | Sin definir | — | — | — | `Pago simulado` |

Restricciones de tabla:

- `UNIQUE (id_suscripcion, periodo)`
- `FOREIGN KEY (id_suscripcion) REFERENCES Suscripcion(id_suscripcion) ON DELETE RESTRICT`
- `FOREIGN KEY (id_movimiento) REFERENCES Movimiento(id_movimiento) ON DELETE RESTRICT`

## Prestamo

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_prestamo` | INTEGER | Identificador de Prestamo. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_usuario` | INTEGER | Referencia a Usuario.id_usuario. | No | Sin definir | — | Usuario.id_usuario | `NOT NULL` | `1` |
| `id_cuenta` | INTEGER | Referencia a Cuenta.id_cuenta. | No | Sin definir | — | Cuenta.id_cuenta | `NOT NULL` | `1` |
| `entidad` | TEXT | Entidad que concede el préstamo. | No | Sin definir | — | — | `NOT NULL CHECK (length(trim(entidad)) BETWEEN 1 AND 100)` | `Entidad ficticia` |
| `capital_centimos` | INTEGER | Principal desembolsado en céntimos. | No | Sin definir | — | — | `NOT NULL CHECK (capital_centimos > 0)` | `1000` |
| `interes_total_centimos` | INTEGER | Interés pactado en céntimos. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (interes_total_centimos >= 0)` | `100` |
| `otros_costos_centimos` | INTEGER | Otros costos financieros en céntimos. | No | 0 | — | — | `NOT NULL DEFAULT 0 CHECK (otros_costos_centimos >= 0)` | `10` |
| `fecha_desembolso` | TEXT | Día de recepción del capital. | No | Sin definir | — | — | `NOT NULL CHECK ( length(fecha_desembolso) = 10 AND date(fecha_desembolso, '+0 days') IS NOT NULL AND date(fecha_desembolso, '+0 days') = fecha_desembolso )` | `2026-01-02` |
| `fecha_vencimiento` | TEXT | Último día pactado para el préstamo. | No | Sin definir | — | — | `CHECK ( fecha_vencimiento IS NULL OR ( length(fecha_vencimiento) = 10 AND date(fecha_vencimiento, '+0 days') IS NOT NULL AND date(fecha_vencimiento, '+0 days') = fecha_vencimiento AND fecha_vencimiento >= fecha_desembolso ) )` | `2026-06-02` |
| `numero_cuotas` | INTEGER | Número pactado de cuotas. | No | 1 | — | — | `NOT NULL DEFAULT 1 CHECK (numero_cuotas > 0)` | `5` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |

Restricciones de tabla:

- `FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario) ON DELETE RESTRICT`
- `FOREIGN KEY (id_cuenta) REFERENCES Cuenta(id_cuenta) ON DELETE RESTRICT`

## Presupuesto

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_presupuesto` | INTEGER | Identificador de Presupuesto. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_usuario` | INTEGER | Referencia a Usuario.id_usuario. | No | Sin definir | — | Usuario.id_usuario | `NOT NULL` | `1` |
| `id_categoria` | INTEGER | Referencia a Categoria.id_categoria. | No | Sin definir | — | Categoria.id_categoria | `NOT NULL` | `1` |
| `periodo` | TEXT | Mes de imputación con formato AAAA-MM. | No | Sin definir | — | — | `NOT NULL CHECK ( length(periodo) = 7 AND date(periodo \|\| '-01', '+0 days') IS NOT NULL AND strftime('%Y-%m', periodo \|\| '-01') = periodo )` | `2026-01` |
| `limite_centimos` | INTEGER | Tope de gasto del período en céntimos. | No | Sin definir | — | — | `NOT NULL CHECK (limite_centimos > 0)` | `5432` |

Restricciones de tabla:

- `UNIQUE (id_usuario, id_categoria, periodo)`
- `FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario) ON DELETE RESTRICT`
- `FOREIGN KEY (id_categoria) REFERENCES Categoria(id_categoria) ON DELETE RESTRICT`

## Suscripcion

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_suscripcion` | INTEGER | Identificador de Suscripcion. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_usuario` | INTEGER | Referencia a Usuario.id_usuario. | No | Sin definir | — | Usuario.id_usuario | `NOT NULL` | `1` |
| `id_categoria` | INTEGER | Referencia a Categoria.id_categoria. | No | Sin definir | — | Categoria.id_categoria | `NOT NULL` | `1` |
| `tipo` | TEXT | Clasificación de la entidad. | No | 'GASTO' | — | Categoria.tipo | `NOT NULL DEFAULT 'GASTO' CHECK (tipo = 'GASTO')` | `GASTO` |
| `nombre` | TEXT | Nombre visible en el catálogo o la cuenta. | No | Sin definir | — | — | `NOT NULL COLLATE NOCASE CHECK (length(trim(nombre)) BETWEEN 1 AND 100)` | `Ejemplo local` |
| `precio_centimos` | INTEGER | Precio vigente del servicio en céntimos. | Sí | Sin definir | — | — | `CHECK (precio_centimos > 0)` | `150` |
| `frecuencia` | TEXT | Periodicidad del servicio. | No | Sin definir | — | — | `NOT NULL CHECK (frecuencia IN ( 'MENSUAL', 'TRIMESTRAL', 'ANUAL' ))` | `MENSUAL` |
| `fecha_inicio` | TEXT | Día de inicio del servicio. | No | Sin definir | — | — | `CHECK ( fecha_inicio IS NULL OR ( length(fecha_inicio) = 10 AND date(fecha_inicio, '+0 days') IS NOT NULL AND date(fecha_inicio, '+0 days') = fecha_inicio ) )` | `2026-01-01` |
| `proximo_vencimiento` | TEXT | Fecha prevista del siguiente cargo. | No | Sin definir | — | — | `CHECK ( proximo_vencimiento IS NULL OR ( length(proximo_vencimiento) = 10 AND date(proximo_vencimiento, '+0 days') IS NOT NULL AND date(proximo_vencimiento, '+0 days') = proximo_vencimiento ) )` | `2026-02-01` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |
| `estado` | TEXT | Estado de uso del registro. | No | 'ACTIVA' | — | — | `NOT NULL DEFAULT 'ACTIVA' CHECK (estado IN ( 'ACTIVA', 'PAUSADA', 'CANCELADA' ))` | `ACTIVA` |

Restricciones de tabla:

- `UNIQUE (id_usuario, nombre)`
- `FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario) ON DELETE RESTRICT`
- `FOREIGN KEY (id_categoria, tipo) REFERENCES Categoria(id_categoria, tipo) ON DELETE RESTRICT`

## Transferencia

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_transferencia` | INTEGER | Identificador de Transferencia. | No | Sin definir | Sí | — | `PRIMARY KEY` | `1` |
| `id_cuenta_origen` | INTEGER | Referencia a Cuenta.id_cuenta. | No | Sin definir | — | Cuenta.id_cuenta | `NOT NULL` | `1` |
| `id_cuenta_destino` | INTEGER | Referencia a Cuenta.id_cuenta. | No | Sin definir | — | Cuenta.id_cuenta | `NOT NULL` | `2` |
| `monto_centimos` | INTEGER | Importe de la operación en céntimos. | No | Sin definir | — | — | `NOT NULL CHECK (monto_centimos > 0)` | `150` |
| `fecha` | TEXT | Día de la operación. | No | Sin definir | — | — | `NOT NULL CHECK ( length(fecha) = 10 AND date(fecha, '+0 days') IS NOT NULL AND date(fecha, '+0 days') = fecha )` | `2026-01-03` |
| `descripcion` | TEXT | Detalle descriptivo. | Sí | Sin definir | — | — | — | `Registro de ejemplo` |

Restricciones de tabla:

- `CHECK (id_cuenta_origen <> id_cuenta_destino)`
- `FOREIGN KEY (id_cuenta_origen) REFERENCES Cuenta(id_cuenta) ON DELETE RESTRICT`
- `FOREIGN KEY (id_cuenta_destino) REFERENCES Cuenta(id_cuenta) ON DELETE RESTRICT`

## Usuario

En el alta real el derivado de 32 bytes y el salt de 16 bytes se representan en Base64 canónico de 44 y 24 caracteres. Las pruebas de esquema pueden usar valores sintéticos que no constituyen credenciales de acceso. DATA lee las iteraciones como entero de 64 bits antes de convertir y valida la fecha UTC en formato `yyyy-MM-dd HH:mm:ss`. CORE admite de 600 000 a 2 000 000 de iteraciones, y crea credenciales con 600 000. No se presupone una política histórica de menor coste.

| Columna | Tipo | Descripción | Admite NULL | Predeterminado | PK | FK | Restricciones de columna | Ejemplo sintético |
|---|---|---|---|---|---|---|---|---|
| `id_usuario` | INTEGER | Identificador de Usuario. | No | Sin definir | Sí | — | `PRIMARY KEY CHECK (id_usuario = 1)` | `1` |
| `nombre_usuario` | TEXT | Identificador de acceso local. | No | Sin definir | — | — | `NOT NULL COLLATE NOCASE UNIQUE CHECK (length(trim(nombre_usuario)) BETWEEN 3 AND 50)` | `usuario_prueba` |
| `password_hash` | TEXT | Derivado de contraseña codificado para almacenamiento. | No | Sin definir | — | — | `NOT NULL CHECK (length(password_hash) > 0)` | `derivado_ficticio` |
| `password_salt` | TEXT | Salt codificado para verificar la contraseña. | No | Sin definir | — | — | `NOT NULL CHECK (length(password_salt) > 0)` | `salt_ficticio` |
| `iteraciones` | INTEGER | Factor de trabajo asociado al derivado. | No | Sin definir | — | — | `NOT NULL CHECK (iteraciones > 0)` | `1000` |
| `fecha_creacion` | TEXT | Instante de alta del usuario. | No | CURRENT_TIMESTAMP | — | — | `NOT NULL DEFAULT CURRENT_TIMESTAMP` | `2026-01-01 12:00:00` |
| `estado` | INTEGER | Estado de uso del registro. | No | 1 | — | — | `NOT NULL DEFAULT 1 CHECK (estado IN (0, 1))` | `1` |

## Índices explícitos

| Nombre | Tabla y columnas en orden |
|---|---|
| IX_Movimiento_Categoria | `Movimiento(id_categoria, tipo)` |
| IX_Movimiento_Cuenta | `Movimiento(id_cuenta, fecha)` |
| IX_Movimiento_Metodo | `Movimiento(id_metodo)` |
| IX_Movimiento_Usuario_Fecha | `Movimiento(id_usuario, fecha)` |
| IX_PagoPrestamo_Cuenta | `PagoPrestamo(id_cuenta)` |
| IX_PagoPrestamo_Prestamo | `PagoPrestamo(id_prestamo)` |
| IX_Prestamo_Cuenta | `Prestamo(id_cuenta)` |
| IX_Presupuesto_Periodo | `Presupuesto(periodo)` |
| IX_Transferencia_Destino | `Transferencia(id_cuenta_destino, fecha)` |
| IX_Transferencia_Origen | `Transferencia(id_cuenta_origen, fecha)` |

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

## Extensión V3

Fuente de los cambios en [migration_002_to_003.sql](../database/migration_002_to_003.sql). Las nuevas tablas son STRICT. Salvo indicación expresa, las columnas son obligatorias y carecen de valor predeterminado. Los ID INTEGER PRIMARY KEY se generan al insertar.

| Tabla | Columna | Tipo y restricciones | Significado y ejemplo |
|---|---|---|---|
| Cuenta, Categoria, MetodoPago | identidad | TEXT, inicial vacío | Identidad generada con 16 bytes aleatorios en hexadecimal al migrar o crear. Permanece estable |
| Las tres anteriores | revision | TEXT, inicial vacío | Token aleatorio renovado en la edición o baja. El token leído debe coincidir al escribir |
| Movimiento | metodo_historico | TEXT, admite NULL | Nombre conocido del medio, por ejemplo Efectivo. V2 solo permite recuperar el nombre al migrar |
| Movimiento, Transferencia | anulada | INTEGER, 0 o 1, inicial 0 | 1 excluye el registro de cálculos |
| Ambas | version | INTEGER ≥ 0, inicial 0 | Revisión 1 después del primer cambio |
| Ambas | motivo | TEXT, admite NULL al crear | Último motivo. Las modificaciones exigen de 1 a 250 caracteres tras recortar |
| AuditoriaFinanciera | id | INTEGER PK | Identificador de revisión, por ejemplo 12 |
| AuditoriaFinanciera | id_usuario | INTEGER FK Usuario | Titular 1 |
| AuditoriaFinanciera | id_movimiento, id_transferencia | INTEGER FK a las respectivas tablas, admiten NULL individualmente | Exactamente una referencia, por ejemplo movimiento 14 |
| AuditoriaFinanciera | cuenta_anterior | INTEGER FK Cuenta | Cuenta del movimiento u origen anterior, por ejemplo 3 |
| AuditoriaFinanciera | destino_anterior | INTEGER FK Cuenta, admite NULL | Destino previo de transferencia, por ejemplo 4 |
| AuditoriaFinanciera | categoria_anterior, metodo_anterior | INTEGER FK Categoria y MetodoPago, admiten NULL | Referencias previas de un movimiento, por ejemplo 7 y 9 |
| AuditoriaFinanciera | accion | TEXT | RECTIFICAR o ANULAR |
| AuditoriaFinanciera | version | INTEGER > 0 | Unicidad por operación y versión, por ejemplo 2 |
| AuditoriaFinanciera | motivo | TEXT, longitud recortada de 1 a 250 | Importe incorrecto |
| AuditoriaFinanciera | fecha_utc | TEXT, CURRENT_TIMESTAMP | Hora UTC, ejemplo 2026-01-10 12:00:00 |
| AuditoriaFinanciera | anterior, posterior | TEXT, JSON válido | Instantáneas con identidad, referencias, importe en céntimos, fecha, descripción, estado y versión |
| CambioCatalogo | id | INTEGER PK | Número del evento, por ejemplo 1 |
| CambioCatalogo | entidad, identidad | TEXT | Nombre de tabla y token persistente del elemento |
| CambioCatalogo | registro, id_usuario | INTEGER, titular limitado a 1 | ID de catálogo y titular del sistema local |
| CambioCatalogo | accion, revision | TEXT | EDITAR, REACTIVAR, DESACTIVAR o ELIMINAR y token anterior |
| CambioCatalogo | fecha_utc | TEXT, CURRENT_TIMESTAMP | Hora UTC de la modificación |
| CambioCatalogo | anterior, posterior | TEXT | Valores del catálogo. La eliminación deja el texto JSON null como posterior |
| OrdenFinanciero | secuencia | INTEGER PK | Orden compartido de inserción desde V3, por ejemplo 35 |
| OrdenFinanciero | entidad, registro | TEXT e INTEGER, pareja única | Por ejemplo Transferencia y 42. Sin asignación retrospectiva |

### Objetos adicionales

- IX_CambioCatalogo_Registro indexa entidad y registro. Los índices implícitos de unicidad se cuentan aparte.
- Los triggers Alta, Revision y Eliminar para cada catálogo asignan tokens y conservan cambios. Cuenta_Apertura protege referencias históricas y Cuenta_Baja exige saldo cero.
- Los triggers Orden se aplican a Movimiento, Transferencia, Prestamo y PagoPrestamo. El pago de suscripción usa su movimiento sin generar otra entrada monetaria.
- Conservar, Version y Auditar para movimientos y transferencias bloquean borrados, supervisan revisiones e insertan evidencia. Los dos triggers PagoSuscripcion_Vigente impiden enlazar operaciones anuladas.
- Los seis triggers UPDATE y DELETE de las tres tablas nuevas rechazan alteraciones de su historial.
- VW_Dependencia proyecta entidad, registro, origen y referencia. Las cuatro vistas financieras se describen en [Base de datos](05-BaseDeDatos.md#consultas).


## Extensión V4

Fuente de esta ampliación [migration_003_to_004.sql](../database/migration_003_to_004.sql). Ejemplos sintéticos. Los identificadores y versiones se leen como enteros de 64 bits.

### Columnas añadidas

| Tabla | Columna | Tipo y nulabilidad | Predeterminado y significado |
|---|---|---|---|
| Presupuesto, Suscripcion, Prestamo, PagoPrestamo | version | INTEGER obligatorio | 0, no negativa. Cada modificación exige incrementar una unidad |
| Las cuatro anteriores | motivo | TEXT admite nulo | Sin valor al crear. Al cambiar se exige de 1 a 250 caracteres tras recortar |
| Suscripcion | ancla | TEXT admite nulo | Sin valor inicial por defecto. Referencia del día de calendario, por ejemplo 2024-01-31. Se inicializa con el vencimiento conocido |
| Prestamo, PagoPrestamo | anulado | INTEGER obligatorio | 0 vigente o 1 anulado. Comienza en 0 |

### RegistroServicio

| Columna | Tipo | Condición y ejemplo |
|---|---|---|
| id_pago_suscripcion | INTEGER | PK, identifica el pago histórico, por ejemplo 12 |
| id_suscripcion | INTEGER | Obligatoria, FK a Suscripcion, ejemplo 3 |
| id_movimiento | INTEGER | Obligatoria, única, FK a Movimiento, ejemplo 18 |
| periodo | TEXT | Obligatorio, mes válido AAAA-MM, ejemplo 2024-02 |
| vencimiento | TEXT | Fecha de la obligación, ejemplo 2024-02-29. Nula junto a siguiente en vínculos heredados |
| siguiente | TEXT | Próximo vencimiento, ejemplo 2024-03-31. Si hay fechas, debe ser posterior y el vencimiento corresponder al período |
| anulada | INTEGER | Obligatoria, 0 por defecto, solo 0 o 1 |
| version | INTEGER | Obligatoria, no negativa, 0 por defecto |
| motivo | TEXT | Nulo al crear, exigido al revisar, por ejemplo «Corrección de importe» |
| enlace | INTEGER | Generada virtual, ID del pago si está vigente y NULL al anular. FK diferida a PagoSuscripcion |

### RevisionPlan

| Columna | Tipo | Condición y ejemplo |
|---|---|---|
| id | INTEGER | PK de la revisión, ejemplo 9 |
| id_usuario | INTEGER | Obligatoria, FK a Usuario, titular 1 |
| entidad | TEXT | Obligatoria, ejemplo PagoPrestamo |
| registro | INTEGER | Obligatoria, ID lógico de la entidad, ejemplo 2 |
| version | INTEGER | Obligatoria, única junto con entidad y registro, ejemplo 1 |
| accion | TEXT | Obligatoria, por ejemplo RECTIFICAR, EDITAR, ANULAR o ELIMINAR |
| motivo | TEXT | Obligatorio, 1 a 250 caracteres tras recortar, ejemplo «Corrección de fecha» |
| fecha_utc | TEXT | Obligatoria, CURRENT_TIMESTAMP, ejemplo 2026-01-10 10:30:00 UTC |
| anterior | TEXT | Admite nulo en el DDL. Cuando se informa debe ser JSON válido, por ejemplo `{"version":0}` |
| posterior | TEXT | JSON válido o nulo en la retirada, ejemplo `{"version":1}` |
| cuenta_anterior | INTEGER | FK opcional a Cuenta, ejemplo 4 |
| metodo_anterior | INTEGER | FK opcional a MetodoPago, ejemplo 6 |

### Índice, triggers y vistas

- IX_Servicio_Periodo es único para id_suscripcion y periodo cuando anulada vale 0. La unicidad del movimiento permanece incluso después de anular.
- Version4 y Auditar4 controlan y registran las revisiones de Presupuesto, Suscripcion, Prestamo, PagoPrestamo y RegistroServicio. Retirar4 exige evidencia en los dos primeros y Conservar4 bloquea los borrados de los otros tres.
- TR_RevisionPlan_Update y TR_RevisionPlan_Delete protegen la evidencia. TR_EnlaceServicio valida la correspondencia del pago y TR_EnlaceServicio_Update impide alterar su identidad directamente. Son 19 triggers adicionales. Los dos controles de componentes de PagoPrestamo se reconstruyen para contar pagos vigentes y rechazar contratos anulados.
- VW_SaldoCuenta, VW_DeudaPendiente y VW_FlujoIngresosGastos consideran los nuevos estados. VW_Dependencia incluye cuenta y método anteriores. VW_PagosSuscripcion mantiene la interfaz de pagos vigentes. Para consultar anulaciones se lee RegistroServicio con Movimiento.

## Extensión V5

Los ejemplos son sintéticos. Campos sin valor por defecto requieren un dato explícito excepto las claves INTEGER PRIMARY KEY, que SQLite puede generar. Ambas tablas son STRICT.

| Tabla y columna | Tipo | Obligatoria | Predeterminado | Clave, dominio y finalidad | Ejemplo |
|---|---|---|---|---|---|
| IdentidadFinanciera.id | INTEGER | Sí | Generado | PK de la reserva | 1 |
| IdentidadFinanciera.id_movimiento | INTEGER | Condicional | NULL | UNIQUE, destino de FK de auditoría, exclusivo con transferencia | 41 |
| IdentidadFinanciera.id_transferencia | INTEGER | Condicional | NULL | UNIQUE, destino de FK de auditoría, exclusivo con movimiento | NULL |
| BajaFinanciera.id | INTEGER | Sí | Generado | PK del evento | 7 |
| BajaFinanciera.id_usuario | INTEGER | Sí | Sin definir | FK Usuario.id_usuario, titular local | 1 |
| BajaFinanciera.entidad | TEXT | Sí | Sin definir | Origen admitido por VW_OrigenBaja, único con registro | Movimiento |
| BajaFinanciera.registro | INTEGER | Sí | Sin definir | Identificador operativo retirado | 41 |
| BajaFinanciera.version | INTEGER | Sí | Sin definir | Última versión, mayor o igual a cero | 1 |
| BajaFinanciera.motivo | TEXT | Sí | Sin definir | Longitud recortada de 1 a 250 | Duplicado |
| BajaFinanciera.fecha_utc | TEXT | Sí | CURRENT_TIMESTAMP | Hora UTC de eliminación | 2026-12-19 10:45:00 |
| BajaFinanciera.anterior | TEXT | Sí | Sin definir | JSON válido e idéntico a la proyección de la operación | Imagen de un gasto de 10000 céntimos |

AuditoriaFinanciera conserva columnas y revisiones. Sus FK id_movimiento e id_transferencia pasan a las columnas homónimas de IdentidadFinanciera. La combinación UNIQUE de BajaFinanciera y las claves únicas de identidad generan índices internos. No cambia el inventario de índices explícitos.

| Objeto | Función |
|---|---|
| VW_OrigenBaja | Proyecta entidad, registro, versión e imagen JSON de Movimiento, Transferencia, Prestamo, PagoPrestamo y RegistroServicio. |
| VW_RevisionAbonos | Agrupa por préstamo la suma de 1 más versión por abono existente y de 2 más versión por abono eliminado. |
| TR_Identidad_Mov y TR_Identidad_Tra | Reservan un ID tras cada alta de movimiento o transferencia. |
| TR_IdentidadFinanciera_UPDATE y TR_IdentidadFinanciera_DELETE | Impiden modificar o retirar reservas. |
| TR_BajaFinanciera_UPDATE y TR_BajaFinanciera_DELETE | Protegen las bajas registradas. |
| TR_Baja_Validar | Rechaza una imagen, entidad, registro o versión sin correspondencia. |
| TR_Entidad_Conservar5 | Sustituye los cinco bloqueos incondicionales por la exigencia de baja coincidente. |
| TR_Entidad_Baja | Al insertar la baja, retira exactamente la fila y comprueba el número de cambios. |
| TR_Entidad_NoReutilizar | Rechaza nuevas filas con identificadores retirados. |

En las últimas tres familias, Entidad se sustituye por cada uno de los cinco nombres de VW_OrigenBaja. Los triggers de auditoría de Movimiento y Transferencia, los dos de protección de AuditoriaFinanciera y VW_Dependencia se reconstruyen durante el cambio de FK. Los datos completos y los nombres literales constan en el [DDL](../database/migration_004_to_005.sql).
