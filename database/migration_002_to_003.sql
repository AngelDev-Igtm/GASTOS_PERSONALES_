-- Extensión de V2. El inicializador verifica la copia y valida antes de COMMIT.
PRAGMA foreign_keys = ON;
BEGIN IMMEDIATE;
CREATE TEMP TABLE _origen_v3 (ok INTEGER NOT NULL CHECK(ok=1));
INSERT OR ROLLBACK INTO _origen_v3
SELECT (SELECT user_version FROM pragma_user_version)=2
   AND (SELECT foreign_keys FROM pragma_foreign_keys)=1;
DROP TABLE _origen_v3;

CREATE TABLE CambioCatalogo (
    id INTEGER PRIMARY KEY,
    entidad TEXT NOT NULL,
    identidad TEXT NOT NULL,
    registro INTEGER NOT NULL,
    id_usuario INTEGER NOT NULL CHECK(id_usuario=1),
    accion TEXT NOT NULL,
    revision TEXT NOT NULL,
    fecha_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    anterior TEXT NOT NULL,
    posterior TEXT NOT NULL
) STRICT;

ALTER TABLE Cuenta ADD COLUMN identidad TEXT NOT NULL DEFAULT '';
ALTER TABLE Cuenta ADD COLUMN revision TEXT NOT NULL DEFAULT '';
UPDATE Cuenta SET identidad=hex(randomblob(16)), revision=hex(randomblob(16));
CREATE TRIGGER TR_Cuenta_Alta AFTER INSERT ON Cuenta
BEGIN
    UPDATE Cuenta SET identidad=hex(randomblob(16)), revision=hex(randomblob(16)) WHERE id_cuenta=NEW.id_cuenta;
END;
CREATE TRIGGER TR_Cuenta_Revision AFTER UPDATE OF nombre,descripcion,estado,tipo,saldo_inicial_centimos,fecha_apertura ON Cuenta
BEGIN
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('Cuenta',OLD.identidad,OLD.id_cuenta,1,
        CASE WHEN OLD.estado=NEW.estado THEN 'EDITAR' WHEN NEW.estado=0 THEN 'DESACTIVAR' ELSE 'REACTIVAR' END,OLD.revision,
        json_object('nombre',OLD.nombre, 'descripcion',OLD.descripcion, 'estado',OLD.estado, 'tipo',OLD.tipo, 'saldo_inicial_centimos',OLD.saldo_inicial_centimos, 'fecha_apertura',OLD.fecha_apertura),
        json_object('nombre',NEW.nombre, 'descripcion',NEW.descripcion, 'estado',NEW.estado, 'tipo',NEW.tipo, 'saldo_inicial_centimos',NEW.saldo_inicial_centimos, 'fecha_apertura',NEW.fecha_apertura));
    UPDATE Cuenta SET revision=hex(randomblob(16)) WHERE id_cuenta=NEW.id_cuenta;
END;

ALTER TABLE Categoria ADD COLUMN identidad TEXT NOT NULL DEFAULT '';
ALTER TABLE Categoria ADD COLUMN revision TEXT NOT NULL DEFAULT '';
UPDATE Categoria SET identidad=hex(randomblob(16)), revision=hex(randomblob(16));
CREATE TRIGGER TR_Categoria_Alta AFTER INSERT ON Categoria
BEGIN
    UPDATE Categoria SET identidad=hex(randomblob(16)), revision=hex(randomblob(16)) WHERE id_categoria=NEW.id_categoria;
END;
CREATE TRIGGER TR_Categoria_Revision AFTER UPDATE OF nombre,descripcion,estado,tipo ON Categoria
BEGIN
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('Categoria',OLD.identidad,OLD.id_categoria,1,
        CASE WHEN OLD.estado=NEW.estado THEN 'EDITAR' WHEN NEW.estado=0 THEN 'DESACTIVAR' ELSE 'REACTIVAR' END,OLD.revision,
        json_object('nombre',OLD.nombre, 'descripcion',OLD.descripcion, 'estado',OLD.estado, 'tipo',OLD.tipo),
        json_object('nombre',NEW.nombre, 'descripcion',NEW.descripcion, 'estado',NEW.estado, 'tipo',NEW.tipo));
    UPDATE Categoria SET revision=hex(randomblob(16)) WHERE id_categoria=NEW.id_categoria;
END;

ALTER TABLE MetodoPago ADD COLUMN identidad TEXT NOT NULL DEFAULT '';
ALTER TABLE MetodoPago ADD COLUMN revision TEXT NOT NULL DEFAULT '';
UPDATE MetodoPago SET identidad=hex(randomblob(16)), revision=hex(randomblob(16));
CREATE TRIGGER TR_MetodoPago_Alta AFTER INSERT ON MetodoPago
BEGIN
    UPDATE MetodoPago SET identidad=hex(randomblob(16)), revision=hex(randomblob(16)) WHERE id_metodo=NEW.id_metodo;
END;
CREATE TRIGGER TR_MetodoPago_Revision AFTER UPDATE OF nombre,descripcion,estado ON MetodoPago
BEGIN
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('MetodoPago',OLD.identidad,OLD.id_metodo,1,
        CASE WHEN OLD.estado=NEW.estado THEN 'EDITAR' WHEN NEW.estado=0 THEN 'DESACTIVAR' ELSE 'REACTIVAR' END,OLD.revision,
        json_object('nombre',OLD.nombre, 'descripcion',OLD.descripcion, 'estado',OLD.estado),
        json_object('nombre',NEW.nombre, 'descripcion',NEW.descripcion, 'estado',NEW.estado));
    UPDATE MetodoPago SET revision=hex(randomblob(16)) WHERE id_metodo=NEW.id_metodo;
END;

CREATE TABLE AuditoriaFinanciera (
    id INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL REFERENCES Usuario(id_usuario),
    id_movimiento INTEGER REFERENCES Movimiento(id_movimiento),
    id_transferencia INTEGER REFERENCES Transferencia(id_transferencia),
    cuenta_anterior INTEGER NOT NULL REFERENCES Cuenta(id_cuenta),
    destino_anterior INTEGER REFERENCES Cuenta(id_cuenta),
    categoria_anterior INTEGER REFERENCES Categoria(id_categoria),
    metodo_anterior INTEGER REFERENCES MetodoPago(id_metodo),
    accion TEXT NOT NULL CHECK(accion IN ('RECTIFICAR','ANULAR')),
    version INTEGER NOT NULL CHECK(version>0),
    fecha_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    motivo TEXT NOT NULL CHECK(length(trim(motivo)) BETWEEN 1 AND 250),
    anterior TEXT NOT NULL CHECK(json_valid(anterior)),
    posterior TEXT NOT NULL CHECK(json_valid(posterior)),
    CHECK((id_movimiento IS NULL) <> (id_transferencia IS NULL)),
    UNIQUE(id_movimiento,version),
    UNIQUE(id_transferencia,version)
) STRICT;

-- El orden global solo se conoce a partir de V3.
CREATE TABLE OrdenFinanciero (
    secuencia INTEGER PRIMARY KEY,
    entidad TEXT NOT NULL,
    registro INTEGER NOT NULL,
    UNIQUE(entidad,registro)
) STRICT;
CREATE TRIGGER TR_AuditoriaFinanciera_DELETE BEFORE DELETE ON AuditoriaFinanciera
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_AuditoriaFinanciera_UPDATE BEFORE UPDATE ON AuditoriaFinanciera
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_CambioCatalogo_DELETE BEFORE DELETE ON CambioCatalogo
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_CambioCatalogo_UPDATE BEFORE UPDATE ON CambioCatalogo
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_OrdenFinanciero_DELETE BEFORE DELETE ON OrdenFinanciero
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_OrdenFinanciero_UPDATE BEFORE UPDATE ON OrdenFinanciero
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;

CREATE TRIGGER TR_Movimiento_Orden AFTER INSERT ON Movimiento
BEGIN
    INSERT INTO OrdenFinanciero(entidad,registro) VALUES('Movimiento',NEW.id_movimiento);
END;

ALTER TABLE Movimiento ADD COLUMN metodo_historico TEXT;
UPDATE Movimiento SET metodo_historico=(SELECT nombre FROM MetodoPago p WHERE p.id_metodo=Movimiento.id_metodo);
ALTER TABLE Movimiento ADD COLUMN anulada INTEGER NOT NULL DEFAULT 0 CHECK(anulada IN (0,1));
ALTER TABLE Movimiento ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE Movimiento ADD COLUMN motivo TEXT;

CREATE TRIGGER TR_Movimiento_Conservar BEFORE DELETE ON Movimiento
BEGIN
    SELECT RAISE(ABORT,'Use la anulacion financiera');
END;
CREATE TRIGGER TR_Movimiento_Version BEFORE UPDATE ON Movimiento
WHEN OLD.anulada=1 OR NEW.version<>OLD.version+1 OR OLD.id_movimiento<>NEW.id_movimiento
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR (NEW.anulada=1 AND (NEW.id_usuario IS NOT OLD.id_usuario
        OR NEW.id_cuenta IS NOT OLD.id_cuenta
        OR NEW.id_categoria IS NOT OLD.id_categoria
        OR NEW.id_metodo IS NOT OLD.id_metodo
        OR NEW.metodo_historico IS NOT OLD.metodo_historico
        OR NEW.tipo IS NOT OLD.tipo
        OR NEW.fecha IS NOT OLD.fecha
        OR NEW.monto_centimos IS NOT OLD.monto_centimos
        OR NEW.descripcion IS NOT OLD.descripcion))
    OR NEW.id_usuario<>OLD.id_usuario
    OR EXISTS(SELECT 1 FROM PagoSuscripcion WHERE id_movimiento=OLD.id_movimiento)
BEGIN
    SELECT RAISE(ABORT,'Operacion vinculada, anulada o revision invalida');
END;
CREATE TRIGGER TR_Movimiento_Auditar AFTER UPDATE ON Movimiento
BEGIN
    INSERT INTO AuditoriaFinanciera(id_usuario,id_movimiento,cuenta_anterior,destino_anterior,
        categoria_anterior,metodo_anterior,accion,version,motivo,anterior,posterior)
    VALUES(OLD.id_usuario,OLD.id_movimiento,OLD.id_cuenta,NULL,OLD.id_categoria,OLD.id_metodo,
        CASE NEW.anulada WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.version,NEW.motivo,
        json_object('id_movimiento',OLD.id_movimiento, 'id_usuario',OLD.id_usuario, 'id_cuenta',OLD.id_cuenta, 'id_categoria',OLD.id_categoria, 'id_metodo',OLD.id_metodo, 'metodo_historico',OLD.metodo_historico, 'tipo',OLD.tipo, 'fecha',OLD.fecha, 'monto_centimos',OLD.monto_centimos, 'descripcion',OLD.descripcion, 'version',OLD.version, 'anulada',OLD.anulada),
        json_object('id_movimiento',NEW.id_movimiento, 'id_usuario',NEW.id_usuario, 'id_cuenta',NEW.id_cuenta, 'id_categoria',NEW.id_categoria, 'id_metodo',NEW.id_metodo, 'metodo_historico',NEW.metodo_historico, 'tipo',NEW.tipo, 'fecha',NEW.fecha, 'monto_centimos',NEW.monto_centimos, 'descripcion',NEW.descripcion, 'version',NEW.version, 'anulada',NEW.anulada));
END;

CREATE TRIGGER TR_Transferencia_Orden AFTER INSERT ON Transferencia
BEGIN
    INSERT INTO OrdenFinanciero(entidad,registro) VALUES('Transferencia',NEW.id_transferencia);
END;

ALTER TABLE Transferencia ADD COLUMN anulada INTEGER NOT NULL DEFAULT 0 CHECK(anulada IN (0,1));
ALTER TABLE Transferencia ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE Transferencia ADD COLUMN motivo TEXT;

CREATE TRIGGER TR_Transferencia_Conservar BEFORE DELETE ON Transferencia
BEGIN
    SELECT RAISE(ABORT,'Use la anulacion financiera');
END;
CREATE TRIGGER TR_Transferencia_Version BEFORE UPDATE ON Transferencia
WHEN OLD.anulada=1 OR NEW.version<>OLD.version+1 OR OLD.id_transferencia<>NEW.id_transferencia
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR (NEW.anulada=1 AND (NEW.id_cuenta_origen IS NOT OLD.id_cuenta_origen
        OR NEW.id_cuenta_destino IS NOT OLD.id_cuenta_destino
        OR NEW.fecha IS NOT OLD.fecha
        OR NEW.monto_centimos IS NOT OLD.monto_centimos
        OR NEW.descripcion IS NOT OLD.descripcion))
BEGIN
    SELECT RAISE(ABORT,'Operacion vinculada, anulada o revision invalida');
END;
CREATE TRIGGER TR_Transferencia_Auditar AFTER UPDATE ON Transferencia
BEGIN
    INSERT INTO AuditoriaFinanciera(id_usuario,id_transferencia,cuenta_anterior,destino_anterior,
        categoria_anterior,metodo_anterior,accion,version,motivo,anterior,posterior)
    VALUES((SELECT id_usuario FROM Cuenta WHERE id_cuenta=OLD.id_cuenta_origen),OLD.id_transferencia,OLD.id_cuenta_origen,OLD.id_cuenta_destino,NULL,NULL,
        CASE NEW.anulada WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.version,NEW.motivo,
        json_object('id_transferencia',OLD.id_transferencia, 'id_cuenta_origen',OLD.id_cuenta_origen, 'id_cuenta_destino',OLD.id_cuenta_destino, 'fecha',OLD.fecha, 'monto_centimos',OLD.monto_centimos, 'descripcion',OLD.descripcion, 'version',OLD.version, 'anulada',OLD.anulada),
        json_object('id_transferencia',NEW.id_transferencia, 'id_cuenta_origen',NEW.id_cuenta_origen, 'id_cuenta_destino',NEW.id_cuenta_destino, 'fecha',NEW.fecha, 'monto_centimos',NEW.monto_centimos, 'descripcion',NEW.descripcion, 'version',NEW.version, 'anulada',NEW.anulada));
END;

CREATE TRIGGER TR_Prestamo_Orden AFTER INSERT ON Prestamo
BEGIN
    INSERT INTO OrdenFinanciero(entidad,registro) VALUES('Prestamo',NEW.id_prestamo);
END;

CREATE TRIGGER TR_PagoPrestamo_Orden AFTER INSERT ON PagoPrestamo
BEGIN
    INSERT INTO OrdenFinanciero(entidad,registro) VALUES('PagoPrestamo',NEW.id_pago_prestamo);
END;

CREATE TRIGGER TR_PagoSuscripcion_Vigente_INSERT BEFORE INSERT ON PagoSuscripcion
WHEN EXISTS(SELECT 1 FROM Movimiento WHERE id_movimiento=NEW.id_movimiento AND anulada=1)
BEGIN
    SELECT RAISE(ABORT,'Movimiento anulado');
END;

CREATE TRIGGER TR_PagoSuscripcion_Vigente_UPDATE BEFORE UPDATE ON PagoSuscripcion
WHEN EXISTS(SELECT 1 FROM Movimiento WHERE id_movimiento=NEW.id_movimiento AND anulada=1)
BEGIN
    SELECT RAISE(ABORT,'Movimiento anulado');
END;

CREATE VIEW VW_Dependencia AS
SELECT 'Cuenta' entidad, id_cuenta registro, 'Movimiento' origen, id_movimiento referencia FROM Movimiento
UNION ALL SELECT 'Cuenta',id_cuenta_origen,'Salida',id_transferencia FROM Transferencia
UNION ALL SELECT 'Cuenta',id_cuenta_destino,'Entrada',id_transferencia FROM Transferencia
UNION ALL SELECT 'Cuenta',id_cuenta,'Prestamo',id_prestamo FROM Prestamo
UNION ALL SELECT 'Cuenta',id_cuenta,'PagoPrestamo',id_pago_prestamo FROM PagoPrestamo
UNION ALL SELECT 'Categoria',id_categoria,'Movimiento',id_movimiento FROM Movimiento
UNION ALL SELECT 'Categoria',id_categoria,'Suscripcion',id_suscripcion FROM Suscripcion
UNION ALL SELECT 'Categoria',id_categoria,'Presupuesto',id_presupuesto FROM Presupuesto
UNION ALL SELECT 'MetodoPago',id_metodo,'Movimiento',id_movimiento FROM Movimiento
UNION ALL SELECT 'MetodoPago',id_metodo,'PagoPrestamo',id_pago_prestamo FROM PagoPrestamo
UNION ALL SELECT 'Cuenta',cuenta_anterior,'Auditoria',id FROM AuditoriaFinanciera
UNION ALL SELECT 'Cuenta',destino_anterior,'Auditoria',id FROM AuditoriaFinanciera
UNION ALL SELECT 'Categoria',categoria_anterior,'Auditoria',id FROM AuditoriaFinanciera
UNION ALL SELECT 'MetodoPago',metodo_anterior,'Auditoria',id FROM AuditoriaFinanciera;

CREATE TRIGGER TR_Cuenta_Apertura BEFORE UPDATE OF fecha_apertura,saldo_inicial_centimos ON Cuenta
WHEN (OLD.fecha_apertura<>NEW.fecha_apertura OR OLD.saldo_inicial_centimos<>NEW.saldo_inicial_centimos)
  AND EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Cuenta' AND registro=OLD.id_cuenta)
BEGIN
    SELECT RAISE(ABORT,'Apertura con historial');
END;

DROP VIEW VW_FlujoIngresosGastos;
DROP VIEW VW_PagosSuscripcion;
DROP VIEW VW_SaldoCuenta;
CREATE VIEW VW_FlujoIngresosGastos AS
SELECT
    id_usuario,
    fecha,
    tipo,
    id_categoria,
    monto_centimos
FROM Movimiento
WHERE anulada=0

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
    ON m.id_movimiento = ps.id_movimiento AND m.anulada=0;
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
        WHERE anulada=0 AND id_cuenta = c.id_cuenta
    ), 0)

    + COALESCE((
        SELECT SUM(monto_centimos)
        FROM Transferencia
        WHERE anulada=0 AND id_cuenta_destino = c.id_cuenta
    ), 0)

    - COALESCE((
        SELECT SUM(monto_centimos)
        FROM Transferencia
        WHERE anulada=0 AND id_cuenta_origen = c.id_cuenta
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

CREATE TRIGGER TR_Cuenta_Baja BEFORE UPDATE OF estado ON Cuenta
WHEN NEW.estado=0 AND OLD.estado=1
 AND (SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=OLD.id_cuenta) IS NOT 0
BEGIN
    SELECT RAISE(ABORT,'Saldo distinto de cero');
END;
CREATE TRIGGER TR_Cuenta_Eliminar BEFORE DELETE ON Cuenta
BEGIN
    SELECT RAISE(ABORT,'La cuenta conserva saldo')
    WHERE (SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=OLD.id_cuenta) IS NOT 0;
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('Cuenta',OLD.identidad,OLD.id_cuenta,1,'ELIMINAR',OLD.revision,
        json_object('nombre',OLD.nombre,'descripcion',OLD.descripcion,'estado',OLD.estado,'tipo',OLD.tipo,'saldo_inicial_centimos',OLD.saldo_inicial_centimos,'fecha_apertura',OLD.fecha_apertura),'null');
END;

CREATE TRIGGER TR_Categoria_Eliminar BEFORE DELETE ON Categoria
BEGIN
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('Categoria',OLD.identidad,OLD.id_categoria,1,'ELIMINAR',OLD.revision,
        json_object('nombre',OLD.nombre,'descripcion',OLD.descripcion,'estado',OLD.estado,'tipo',OLD.tipo),'null');
END;

CREATE TRIGGER TR_MetodoPago_Eliminar BEFORE DELETE ON MetodoPago
BEGIN
    INSERT INTO CambioCatalogo(entidad,identidad,registro,id_usuario,accion,revision,anterior,posterior)
    VALUES('MetodoPago',OLD.identidad,OLD.id_metodo,1,'ELIMINAR',OLD.revision,
        json_object('nombre',OLD.nombre,'descripcion',OLD.descripcion,'estado',OLD.estado),'null');
END;

CREATE INDEX IX_CambioCatalogo_Registro ON CambioCatalogo(entidad,registro);
PRAGMA user_version = 3;
COMMIT;
