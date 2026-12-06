PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS Categoria (
    id_categoria INTEGER PRIMARY KEY,
    nombre TEXT NOT NULL COLLATE NOCASE
        CHECK (length(trim(nombre)) BETWEEN 1 AND 80),
    tipo TEXT NOT NULL
        CHECK (tipo IN ('INGRESO', 'GASTO')),
    descripcion TEXT,
    estado INTEGER NOT NULL DEFAULT 1
        CHECK (estado IN (0, 1)),
    UNIQUE (nombre, tipo),
    UNIQUE (id_categoria, tipo)
) STRICT;
CREATE TABLE IF NOT EXISTS Configuracion (
    clave TEXT PRIMARY KEY NOT NULL,
    valor TEXT NOT NULL
) STRICT;
CREATE TABLE IF NOT EXISTS Cuenta (
    id_cuenta INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL,
    nombre TEXT NOT NULL COLLATE NOCASE
        CHECK (length(trim(nombre)) BETWEEN 1 AND 80),
    tipo TEXT NOT NULL
        CHECK (tipo IN ('EFECTIVO', 'BANCARIA', 'BILLETERA')),
    saldo_inicial_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (saldo_inicial_centimos >= 0),
    fecha_apertura TEXT NOT NULL
        CHECK (
            length(fecha_apertura) = 10
            AND date(fecha_apertura, '+0 days') IS NOT NULL
            AND date(fecha_apertura, '+0 days') = fecha_apertura
        ),
    descripcion TEXT,
    estado INTEGER NOT NULL DEFAULT 1
        CHECK (estado IN (0, 1)),

    UNIQUE (id_usuario, nombre),

    FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS MetodoPago (
    id_metodo INTEGER PRIMARY KEY,
    nombre TEXT NOT NULL COLLATE NOCASE UNIQUE
        CHECK (length(trim(nombre)) BETWEEN 1 AND 80),
    descripcion TEXT,
    estado INTEGER NOT NULL DEFAULT 1
        CHECK (estado IN (0, 1))
) STRICT;
CREATE TABLE IF NOT EXISTS Movimiento (
    id_movimiento INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL,
    id_categoria INTEGER NOT NULL,
    id_metodo INTEGER NOT NULL,
    tipo TEXT NOT NULL
        CHECK (tipo IN ('INGRESO', 'GASTO')),
    monto_centimos INTEGER NOT NULL
        CHECK (monto_centimos > 0),
    fecha TEXT NOT NULL
        CHECK (
            length(fecha) = 10
            AND date(fecha, '+0 days') IS NOT NULL
            AND date(fecha, '+0 days') = fecha
        ),
    descripcion TEXT NOT NULL
        CHECK (length(trim(descripcion)) BETWEEN 1 AND 250),
    fecha_registro TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_modificacion TEXT, id_cuenta INTEGER
REFERENCES Cuenta(id_cuenta)
ON DELETE RESTRICT,

    FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_categoria, tipo)
        REFERENCES Categoria(id_categoria, tipo)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_metodo)
        REFERENCES MetodoPago(id_metodo)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS PagoPrestamo (
    id_pago_prestamo INTEGER PRIMARY KEY,
    id_prestamo INTEGER NOT NULL,
    id_cuenta INTEGER NOT NULL,
    id_metodo INTEGER NOT NULL,
    fecha_pago TEXT NOT NULL
        CHECK (
            length(fecha_pago) = 10
            AND date(fecha_pago, '+0 days') IS NOT NULL
            AND date(fecha_pago, '+0 days') = fecha_pago
        ),
    capital_pagado_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (capital_pagado_centimos >= 0),
    interes_pagado_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (interes_pagado_centimos >= 0),
    otros_costos_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (otros_costos_centimos >= 0),
    observacion TEXT,

    CHECK (
        capital_pagado_centimos
        + interes_pagado_centimos
        + otros_costos_centimos > 0
    ),

    FOREIGN KEY (id_prestamo)
        REFERENCES Prestamo(id_prestamo)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_cuenta)
        REFERENCES Cuenta(id_cuenta)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_metodo)
        REFERENCES MetodoPago(id_metodo)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS PagoSuscripcion (
    id_pago_suscripcion INTEGER PRIMARY KEY,
    id_suscripcion INTEGER NOT NULL,
    id_movimiento INTEGER NOT NULL UNIQUE,
    periodo TEXT NOT NULL
        CHECK (
            length(periodo) = 7
            AND date(periodo || '-01', '+0 days') IS NOT NULL
            AND strftime('%Y-%m', periodo || '-01') = periodo
        ),
    observacion TEXT,

    UNIQUE (id_suscripcion, periodo),

    FOREIGN KEY (id_suscripcion)
        REFERENCES Suscripcion(id_suscripcion)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_movimiento)
        REFERENCES Movimiento(id_movimiento)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS Prestamo (
    id_prestamo INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL,
    id_cuenta INTEGER NOT NULL,
    entidad TEXT NOT NULL
        CHECK (length(trim(entidad)) BETWEEN 1 AND 100),
    capital_centimos INTEGER NOT NULL
        CHECK (capital_centimos > 0),
    interes_total_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (interes_total_centimos >= 0),
    otros_costos_centimos INTEGER NOT NULL DEFAULT 0
        CHECK (otros_costos_centimos >= 0),
    fecha_desembolso TEXT NOT NULL
        CHECK (
            length(fecha_desembolso) = 10
            AND date(fecha_desembolso, '+0 days') IS NOT NULL
            AND date(fecha_desembolso, '+0 days') = fecha_desembolso
        ),
    fecha_vencimiento TEXT
        CHECK (
            fecha_vencimiento IS NULL
            OR (
                length(fecha_vencimiento) = 10
                AND date(fecha_vencimiento, '+0 days') IS NOT NULL
                AND date(fecha_vencimiento, '+0 days') = fecha_vencimiento
                AND fecha_vencimiento >= fecha_desembolso
            )
        ),
    numero_cuotas INTEGER NOT NULL DEFAULT 1
        CHECK (numero_cuotas > 0),
    descripcion TEXT,

    FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_cuenta)
        REFERENCES Cuenta(id_cuenta)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS Presupuesto (
    id_presupuesto INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL,
    id_categoria INTEGER NOT NULL,
    periodo TEXT NOT NULL
        CHECK (
            length(periodo) = 7
            AND date(periodo || '-01', '+0 days') IS NOT NULL
            AND strftime('%Y-%m', periodo || '-01') = periodo
        ),
    limite_centimos INTEGER NOT NULL
        CHECK (limite_centimos > 0),

    UNIQUE (id_usuario, id_categoria, periodo),

    FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_categoria)
        REFERENCES Categoria(id_categoria)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS Suscripcion (
    id_suscripcion INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL,
    id_categoria INTEGER NOT NULL,
    tipo TEXT NOT NULL DEFAULT 'GASTO'
        CHECK (tipo = 'GASTO'),
    nombre TEXT NOT NULL COLLATE NOCASE
        CHECK (length(trim(nombre)) BETWEEN 1 AND 100),
    precio_centimos INTEGER
        CHECK (precio_centimos > 0),
    frecuencia TEXT NOT NULL
        CHECK (frecuencia IN (
            'MENSUAL',
            'TRIMESTRAL',
            'ANUAL'
        )),
    fecha_inicio TEXT
        CHECK (
            fecha_inicio IS NULL
            OR (
                length(fecha_inicio) = 10
                AND date(fecha_inicio, '+0 days') IS NOT NULL
                AND date(fecha_inicio, '+0 days') = fecha_inicio
            )
        ),
    proximo_vencimiento TEXT
        CHECK (
            proximo_vencimiento IS NULL
            OR (
                length(proximo_vencimiento) = 10
                AND date(proximo_vencimiento, '+0 days') IS NOT NULL
                AND date(proximo_vencimiento, '+0 days') = proximo_vencimiento
            )
        ),
    descripcion TEXT,
    estado TEXT NOT NULL DEFAULT 'ACTIVA'
        CHECK (estado IN (
            'ACTIVA',
            'PAUSADA',
            'CANCELADA'
        )),

    UNIQUE (id_usuario, nombre),

    FOREIGN KEY (id_usuario)
        REFERENCES Usuario(id_usuario)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_categoria, tipo)
        REFERENCES Categoria(id_categoria, tipo)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS Transferencia (
    id_transferencia INTEGER PRIMARY KEY,
    id_cuenta_origen INTEGER NOT NULL,
    id_cuenta_destino INTEGER NOT NULL,
    monto_centimos INTEGER NOT NULL
        CHECK (monto_centimos > 0),
    fecha TEXT NOT NULL
        CHECK (
            length(fecha) = 10
            AND date(fecha, '+0 days') IS NOT NULL
            AND date(fecha, '+0 days') = fecha
        ),
    descripcion TEXT,

    CHECK (id_cuenta_origen <> id_cuenta_destino),

    FOREIGN KEY (id_cuenta_origen)
        REFERENCES Cuenta(id_cuenta)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_cuenta_destino)
        REFERENCES Cuenta(id_cuenta)
        ON DELETE RESTRICT
) STRICT;
CREATE TABLE IF NOT EXISTS Usuario (
    id_usuario INTEGER PRIMARY KEY
        CHECK (id_usuario = 1),
    nombre_usuario TEXT NOT NULL COLLATE NOCASE UNIQUE
        CHECK (length(trim(nombre_usuario)) BETWEEN 3 AND 50),
    password_hash TEXT NOT NULL
        CHECK (length(password_hash) > 0),
    password_salt TEXT NOT NULL
        CHECK (length(password_salt) > 0),
    iteraciones INTEGER NOT NULL
        CHECK (iteraciones > 0),
    fecha_creacion TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    estado INTEGER NOT NULL DEFAULT 1
        CHECK (estado IN (0, 1))
) STRICT;
CREATE VIEW VW_DeudaPendiente AS
SELECT
    p.id_prestamo,
    p.id_usuario,
    p.entidad,

    p.capital_centimos
    - COALESCE(
        SUM(a.capital_pagado_centimos), 0
    ) AS capital_pendiente_centimos,

    p.interes_total_centimos
    - COALESCE(
        SUM(a.interes_pagado_centimos), 0
    ) AS interes_pendiente_centimos,

    p.otros_costos_centimos
    - COALESCE(
        SUM(a.otros_costos_centimos), 0
    ) AS otros_pendientes_centimos,

    p.capital_centimos
    + p.interes_total_centimos
    + p.otros_costos_centimos
    - COALESCE(
        SUM(
            a.capital_pagado_centimos
            + a.interes_pagado_centimos
            + a.otros_costos_centimos
        ), 0
    ) AS total_pendiente_centimos

FROM Prestamo p
LEFT JOIN PagoPrestamo a
    ON a.id_prestamo = p.id_prestamo
GROUP BY p.id_prestamo;
CREATE VIEW VW_FlujoIngresosGastos AS
SELECT
    id_usuario,
    fecha,
    tipo,
    id_categoria,
    monto_centimos
FROM Movimiento

UNION ALL

SELECT
    p.id_usuario,
    a.fecha_pago,
    'GASTO',
    NULL,
    a.interes_pagado_centimos
        + a.otros_costos_centimos
FROM PagoPrestamo a
INNER JOIN Prestamo p
    ON p.id_prestamo = a.id_prestamo
WHERE a.interes_pagado_centimos
    + a.otros_costos_centimos > 0;
CREATE VIEW VW_PagosSuscripcion AS
SELECT
    ps.id_pago_suscripcion,
    ps.id_suscripcion,
    ps.id_movimiento,
    ps.periodo,
    m.fecha AS fecha_pago,
    m.monto_centimos AS monto_pagado_centimos,
    ps.observacion
FROM PagoSuscripcion ps
INNER JOIN Movimiento m
    ON m.id_movimiento = ps.id_movimiento;
CREATE VIEW VW_SaldoCuenta AS
SELECT
    c.id_cuenta,
    c.id_usuario,
    c.nombre,
    c.estado,
    c.saldo_inicial_centimos

    + COALESCE((
        SELECT SUM(
            CASE tipo
                WHEN 'INGRESO' THEN monto_centimos
                ELSE -monto_centimos
            END
        )
        FROM Movimiento
        WHERE id_cuenta = c.id_cuenta
    ), 0)

    + COALESCE((
        SELECT SUM(monto_centimos)
        FROM Transferencia
        WHERE id_cuenta_destino = c.id_cuenta
    ), 0)

    - COALESCE((
        SELECT SUM(monto_centimos)
        FROM Transferencia
        WHERE id_cuenta_origen = c.id_cuenta
    ), 0)

    + COALESCE((
        SELECT SUM(capital_centimos)
        FROM Prestamo
        WHERE id_cuenta = c.id_cuenta
    ), 0)

    - COALESCE((
        SELECT SUM(
            capital_pagado_centimos
            + interes_pagado_centimos
            + otros_costos_centimos
        )
        FROM PagoPrestamo
        WHERE id_cuenta = c.id_cuenta
    ), 0)

    AS saldo_centimos

FROM Cuenta c;
CREATE INDEX IX_Movimiento_Categoria
ON Movimiento(id_categoria, tipo);
CREATE INDEX IX_Movimiento_Cuenta
ON Movimiento(id_cuenta, fecha);
CREATE INDEX IX_Movimiento_Metodo
ON Movimiento(id_metodo);
CREATE INDEX IX_Movimiento_Usuario_Fecha
ON Movimiento(id_usuario, fecha);
CREATE INDEX IX_PagoPrestamo_Cuenta
ON PagoPrestamo(id_cuenta);
CREATE INDEX IX_PagoPrestamo_Prestamo
ON PagoPrestamo(id_prestamo);
CREATE INDEX IX_Prestamo_Cuenta
ON Prestamo(id_cuenta);
CREATE INDEX IX_Presupuesto_Periodo
ON Presupuesto(periodo);
CREATE INDEX IX_Transferencia_Destino
ON Transferencia(id_cuenta_destino, fecha);
CREATE INDEX IX_Transferencia_Origen
ON Transferencia(id_cuenta_origen, fecha);
CREATE TRIGGER TR_Categoria_Tipo
BEFORE UPDATE OF tipo ON Categoria
FOR EACH ROW
WHEN NEW.tipo <> OLD.tipo
BEGIN
    SELECT RAISE(ABORT, 'No se permite cambiar el tipo de categoria');
END;
CREATE TRIGGER TR_Cuenta_Identidad
BEFORE UPDATE OF
    id_usuario,
    fecha_apertura,
    saldo_inicial_centimos
ON Cuenta
FOR EACH ROW
WHEN (
    NEW.id_usuario <> OLD.id_usuario
    OR NEW.fecha_apertura <> OLD.fecha_apertura
    OR NEW.saldo_inicial_centimos <> OLD.saldo_inicial_centimos
)
AND (
    EXISTS (
        SELECT 1 FROM Movimiento
        WHERE id_cuenta = OLD.id_cuenta
    )
    OR EXISTS (
        SELECT 1 FROM Transferencia
        WHERE id_cuenta_origen = OLD.id_cuenta
           OR id_cuenta_destino = OLD.id_cuenta
    )
    OR EXISTS (
        SELECT 1 FROM Prestamo
        WHERE id_cuenta = OLD.id_cuenta
    )
    OR EXISTS (
        SELECT 1 FROM PagoPrestamo
        WHERE id_cuenta = OLD.id_cuenta
    )
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuenta con operaciones registradas'
    );
END;
CREATE TRIGGER TR_Movimiento_Cuenta_Insert
BEFORE INSERT ON Movimiento
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta
    WHERE id_cuenta = NEW.id_cuenta
      AND id_usuario = NEW.id_usuario
      AND fecha_apertura <= NEW.fecha
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuenta obligatoria y fecha valida'
    );
END;
CREATE TRIGGER TR_Movimiento_Cuenta_Update
BEFORE UPDATE ON Movimiento
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta
    WHERE id_cuenta = NEW.id_cuenta
      AND id_usuario = NEW.id_usuario
      AND fecha_apertura <= NEW.fecha
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuenta obligatoria y fecha valida'
    );
END;
CREATE TRIGGER TR_Movimiento_PagoSuscripcion
BEFORE UPDATE OF id_usuario, id_categoria, tipo
ON Movimiento
FOR EACH ROW
WHEN EXISTS (
    SELECT 1
    FROM PagoSuscripcion ps
    JOIN Suscripcion s
        ON s.id_suscripcion = ps.id_suscripcion
    WHERE ps.id_movimiento = OLD.id_movimiento
      AND (
          s.id_usuario <> NEW.id_usuario
          OR s.id_categoria <> NEW.id_categoria
          OR NEW.tipo <> 'GASTO'
      )
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Movimiento asociado a suscripcion'
    );
END;
CREATE TRIGGER TR_PagoPrestamo_Insert
BEFORE INSERT ON PagoPrestamo
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Prestamo p
    JOIN Cuenta c
        ON c.id_usuario = p.id_usuario
    WHERE p.id_prestamo = NEW.id_prestamo
      AND c.id_cuenta = NEW.id_cuenta
      AND NEW.fecha_pago >= p.fecha_desembolso
      AND NEW.fecha_pago >= c.fecha_apertura

      AND NEW.capital_pagado_centimos + COALESCE(
          (
              SELECT SUM(capital_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
          ), 0
      ) <= p.capital_centimos

      AND NEW.interes_pagado_centimos + COALESCE(
          (
              SELECT SUM(interes_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
          ), 0
      ) <= p.interes_total_centimos

      AND NEW.otros_costos_centimos + COALESCE(
          (
              SELECT SUM(otros_costos_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
          ), 0
      ) <= p.otros_costos_centimos
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Pago supera deuda o cuenta/fecha invalida'
    );
END;
CREATE TRIGGER TR_PagoPrestamo_Update
BEFORE UPDATE ON PagoPrestamo
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Prestamo p
    JOIN Cuenta c
        ON c.id_usuario = p.id_usuario
    WHERE p.id_prestamo = NEW.id_prestamo
      AND c.id_cuenta = NEW.id_cuenta
      AND NEW.fecha_pago >= p.fecha_desembolso
      AND NEW.fecha_pago >= c.fecha_apertura

      AND NEW.capital_pagado_centimos + COALESCE(
          (
              SELECT SUM(capital_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
                AND id_pago_prestamo <> OLD.id_pago_prestamo
          ), 0
      ) <= p.capital_centimos

      AND NEW.interes_pagado_centimos + COALESCE(
          (
              SELECT SUM(interes_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
                AND id_pago_prestamo <> OLD.id_pago_prestamo
          ), 0
      ) <= p.interes_total_centimos

      AND NEW.otros_costos_centimos + COALESCE(
          (
              SELECT SUM(otros_costos_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo
                AND id_pago_prestamo <> OLD.id_pago_prestamo
          ), 0
      ) <= p.otros_costos_centimos
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Pago supera deuda o cuenta/fecha invalida'
    );
END;
CREATE TRIGGER TR_PagoSuscripcion_Insert
BEFORE INSERT ON PagoSuscripcion
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Suscripcion s
    JOIN Movimiento m
        ON m.id_usuario = s.id_usuario
       AND m.id_categoria = s.id_categoria
    WHERE s.id_suscripcion = NEW.id_suscripcion
      AND m.id_movimiento = NEW.id_movimiento
      AND m.tipo = 'GASTO'
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Movimiento incompatible con suscripcion'
    );
END;
CREATE TRIGGER TR_PagoSuscripcion_Update
BEFORE UPDATE ON PagoSuscripcion
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Suscripcion s
    JOIN Movimiento m
        ON m.id_usuario = s.id_usuario
       AND m.id_categoria = s.id_categoria
    WHERE s.id_suscripcion = NEW.id_suscripcion
      AND m.id_movimiento = NEW.id_movimiento
      AND m.tipo = 'GASTO'
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Movimiento incompatible con suscripcion'
    );
END;
CREATE TRIGGER TR_Prestamo_Historial
BEFORE UPDATE OF
    id_usuario,
    id_cuenta,
    fecha_desembolso,
    capital_centimos,
    interes_total_centimos,
    otros_costos_centimos
ON Prestamo
FOR EACH ROW
WHEN EXISTS (
    SELECT 1
    FROM PagoPrestamo
    WHERE id_prestamo = OLD.id_prestamo
)
AND (
    NEW.id_usuario <> OLD.id_usuario
    OR NEW.id_cuenta <> OLD.id_cuenta
    OR NEW.fecha_desembolso <> OLD.fecha_desembolso
    OR NEW.capital_centimos <> OLD.capital_centimos
    OR NEW.interes_total_centimos <> OLD.interes_total_centimos
    OR NEW.otros_costos_centimos <> OLD.otros_costos_centimos
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Prestamo con pagos registrados'
    );
END;
CREATE TRIGGER TR_Prestamo_Insert
BEFORE INSERT ON Prestamo
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta
    WHERE id_cuenta = NEW.id_cuenta
      AND id_usuario = NEW.id_usuario
      AND fecha_apertura <= NEW.fecha_desembolso
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuenta o fecha de prestamo invalida'
    );
END;
CREATE TRIGGER TR_Prestamo_Update
BEFORE UPDATE ON Prestamo
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta
    WHERE id_cuenta = NEW.id_cuenta
      AND id_usuario = NEW.id_usuario
      AND fecha_apertura <= NEW.fecha_desembolso
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuenta o fecha de prestamo invalida'
    );
END;
CREATE TRIGGER TR_Presupuesto_Insert
BEFORE INSERT ON Presupuesto
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1 FROM Categoria
    WHERE id_categoria = NEW.id_categoria
      AND tipo = 'GASTO'
)
BEGIN
    SELECT RAISE(ABORT, 'La categoria debe ser de gasto');
END;
CREATE TRIGGER TR_Presupuesto_Update
BEFORE UPDATE OF id_categoria ON Presupuesto
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1 FROM Categoria
    WHERE id_categoria = NEW.id_categoria
      AND tipo = 'GASTO'
)
BEGIN
    SELECT RAISE(ABORT, 'La categoria debe ser de gasto');
END;
CREATE TRIGGER TR_Suscripcion_Historial
BEFORE UPDATE OF id_usuario, id_categoria
ON Suscripcion
FOR EACH ROW
WHEN (
    NEW.id_usuario <> OLD.id_usuario
    OR NEW.id_categoria <> OLD.id_categoria
)
AND EXISTS (
    SELECT 1
    FROM PagoSuscripcion
    WHERE id_suscripcion = OLD.id_suscripcion
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Suscripcion con historial'
    );
END;
CREATE TRIGGER TR_Transferencia_Insert
BEFORE INSERT ON Transferencia
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta a
    JOIN Cuenta b
        ON a.id_usuario = b.id_usuario
    WHERE a.id_cuenta = NEW.id_cuenta_origen
      AND b.id_cuenta = NEW.id_cuenta_destino
      AND a.fecha_apertura <= NEW.fecha
      AND b.fecha_apertura <= NEW.fecha
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuentas o fecha de transferencia invalidas'
    );
END;
CREATE TRIGGER TR_Transferencia_Update
BEFORE UPDATE ON Transferencia
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Cuenta a
    JOIN Cuenta b
        ON a.id_usuario = b.id_usuario
    WHERE a.id_cuenta = NEW.id_cuenta_origen
      AND b.id_cuenta = NEW.id_cuenta_destino
      AND a.fecha_apertura <= NEW.fecha
      AND b.fecha_apertura <= NEW.fecha
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cuentas o fecha de transferencia invalidas'
    );
END;
PRAGMA user_version = 2;

COMMIT;
