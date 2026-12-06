-- Reconstrucción del esquema V1 para pruebas de migración.

PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

CREATE TABLE Usuario (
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

CREATE TABLE Categoria (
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

CREATE TABLE MetodoPago (
    id_metodo INTEGER PRIMARY KEY,
    nombre TEXT NOT NULL COLLATE NOCASE UNIQUE
        CHECK (length(trim(nombre)) BETWEEN 1 AND 80),
    descripcion TEXT,
    estado INTEGER NOT NULL DEFAULT 1
        CHECK (estado IN (0, 1))
) STRICT;

CREATE TABLE Configuracion (
    clave TEXT PRIMARY KEY NOT NULL,
    valor TEXT NOT NULL
) STRICT;

CREATE TABLE Movimiento (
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
    fecha_modificacion TEXT,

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

CREATE TABLE Presupuesto (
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

CREATE INDEX IX_Movimiento_Usuario_Fecha
ON Movimiento(id_usuario, fecha);

CREATE INDEX IX_Movimiento_Categoria
ON Movimiento(id_categoria, tipo);

CREATE INDEX IX_Movimiento_Metodo
ON Movimiento(id_metodo);

CREATE INDEX IX_Presupuesto_Periodo
ON Presupuesto(periodo);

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

CREATE TRIGGER TR_Categoria_Tipo
BEFORE UPDATE OF tipo ON Categoria
FOR EACH ROW
WHEN NEW.tipo <> OLD.tipo
BEGIN
    SELECT RAISE(ABORT, 'No se permite cambiar el tipo de categoria');
END;

PRAGMA user_version = 1;

COMMIT;
