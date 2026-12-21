-- FINANCE V5. Las identidades y revisiones sobreviven a la operación.
PRAGMA foreign_keys=ON;
BEGIN IMMEDIATE;
CREATE TEMP TABLE _origen5 (ok INTEGER NOT NULL CHECK(ok=1));
INSERT OR ROLLBACK INTO _origen5 SELECT (SELECT user_version FROM pragma_user_version)=4
    AND (SELECT foreign_keys FROM pragma_foreign_keys)=1;
DROP TABLE _origen5;

CREATE TABLE IdentidadFinanciera (
    id INTEGER PRIMARY KEY,
    id_movimiento INTEGER UNIQUE,
    id_transferencia INTEGER UNIQUE,
    CHECK((id_movimiento IS NULL) <> (id_transferencia IS NULL))
) STRICT;
INSERT INTO IdentidadFinanciera(id_movimiento) SELECT id_movimiento FROM Movimiento;
INSERT INTO IdentidadFinanciera(id_transferencia) SELECT id_transferencia FROM Transferencia;
CREATE TRIGGER TR_Identidad_Mov AFTER INSERT ON Movimiento
BEGIN INSERT INTO IdentidadFinanciera(id_movimiento) VALUES(NEW.id_movimiento); END;
CREATE TRIGGER TR_Identidad_Tra AFTER INSERT ON Transferencia
BEGIN INSERT INTO IdentidadFinanciera(id_transferencia) VALUES(NEW.id_transferencia); END;

-- Redirigir las dos FK operativas conservando los datos y el resto de restricciones.
DROP TRIGGER TR_Movimiento_Auditar;
DROP TRIGGER TR_Transferencia_Auditar;
ALTER TABLE AuditoriaFinanciera RENAME TO HistorialV4;
DROP VIEW VW_Dependencia;
CREATE TABLE AuditoriaFinanciera (
    id INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL REFERENCES Usuario(id_usuario),
    id_movimiento INTEGER REFERENCES IdentidadFinanciera(id_movimiento),
    id_transferencia INTEGER REFERENCES IdentidadFinanciera(id_transferencia),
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
INSERT INTO AuditoriaFinanciera SELECT * FROM HistorialV4;
DROP TABLE HistorialV4;
CREATE TRIGGER TR_AuditoriaFinanciera_DELETE BEFORE DELETE ON AuditoriaFinanciera
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
END;
CREATE TRIGGER TR_AuditoriaFinanciera_UPDATE BEFORE UPDATE ON AuditoriaFinanciera
BEGIN
    SELECT RAISE(ABORT,'Historial protegido');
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
CREATE TRIGGER TR_Transferencia_Auditar AFTER UPDATE ON Transferencia
BEGIN
    INSERT INTO AuditoriaFinanciera(id_usuario,id_transferencia,cuenta_anterior,destino_anterior,
        categoria_anterior,metodo_anterior,accion,version,motivo,anterior,posterior)
    VALUES((SELECT id_usuario FROM Cuenta WHERE id_cuenta=OLD.id_cuenta_origen),OLD.id_transferencia,OLD.id_cuenta_origen,OLD.id_cuenta_destino,NULL,NULL,
        CASE NEW.anulada WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.version,NEW.motivo,
        json_object('id_transferencia',OLD.id_transferencia, 'id_cuenta_origen',OLD.id_cuenta_origen, 'id_cuenta_destino',OLD.id_cuenta_destino, 'fecha',OLD.fecha, 'monto_centimos',OLD.monto_centimos, 'descripcion',OLD.descripcion, 'version',OLD.version, 'anulada',OLD.anulada),
        json_object('id_transferencia',NEW.id_transferencia, 'id_cuenta_origen',NEW.id_cuenta_origen, 'id_cuenta_destino',NEW.id_cuenta_destino, 'fecha',NEW.fecha, 'monto_centimos',NEW.monto_centimos, 'descripcion',NEW.descripcion, 'version',NEW.version, 'anulada',NEW.anulada));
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
UNION ALL SELECT 'MetodoPago',metodo_anterior,'Auditoria',id FROM AuditoriaFinanciera
UNION ALL SELECT 'Cuenta',cuenta_anterior,'RevisionPlan',id FROM RevisionPlan
UNION ALL SELECT 'MetodoPago',metodo_anterior,'RevisionPlan',id FROM RevisionPlan;

CREATE TABLE BajaFinanciera (
    id INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL REFERENCES Usuario(id_usuario),
    entidad TEXT NOT NULL,
    registro INTEGER NOT NULL,
    version INTEGER NOT NULL CHECK(version>=0),
    motivo TEXT NOT NULL CHECK(length(trim(motivo)) BETWEEN 1 AND 250),
    fecha_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    anterior TEXT NOT NULL CHECK(json_valid(anterior)),
    UNIQUE(entidad,registro)
) STRICT;
CREATE TRIGGER TR_IdentidadFinanciera_UPDATE BEFORE UPDATE ON IdentidadFinanciera
BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;
CREATE TRIGGER TR_IdentidadFinanciera_DELETE BEFORE DELETE ON IdentidadFinanciera
BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;
CREATE TRIGGER TR_BajaFinanciera_UPDATE BEFORE UPDATE ON BajaFinanciera
BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;
CREATE TRIGGER TR_BajaFinanciera_DELETE BEFORE DELETE ON BajaFinanciera
BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;

-- La instantánea se calcula con datos del motor, nunca con valores del formulario.
CREATE VIEW VW_OrigenBaja(entidad,registro,version,anterior) AS
SELECT 'Movimiento',id_movimiento,version,
    json_object('id_movimiento',id_movimiento,
        'id_usuario',id_usuario,
        'id_cuenta',id_cuenta,
        'id_categoria',id_categoria,
        'id_metodo',id_metodo,
        'metodo_historico',metodo_historico,
        'tipo',tipo,
        'monto_centimos',monto_centimos,
        'fecha',fecha,
        'descripcion',descripcion,
        'fecha_registro',fecha_registro,
        'fecha_modificacion',fecha_modificacion,
        'anulada',anulada,
        'version',version,
        'motivo',motivo)
FROM Movimiento
UNION ALL
SELECT 'Transferencia',id_transferencia,version,
    json_object('id_transferencia',id_transferencia,
        'id_cuenta_origen',id_cuenta_origen,
        'id_cuenta_destino',id_cuenta_destino,
        'monto_centimos',monto_centimos,
        'fecha',fecha,
        'descripcion',descripcion,
        'anulada',anulada,
        'version',version,
        'motivo',motivo)
FROM Transferencia
UNION ALL
SELECT 'Prestamo',id_prestamo,version,
    json_object('id_prestamo',id_prestamo,
        'id_usuario',id_usuario,
        'id_cuenta',id_cuenta,
        'entidad',entidad,
        'capital_centimos',capital_centimos,
        'interes_total_centimos',interes_total_centimos,
        'otros_costos_centimos',otros_costos_centimos,
        'fecha_desembolso',fecha_desembolso,
        'fecha_vencimiento',fecha_vencimiento,
        'numero_cuotas',numero_cuotas,
        'descripcion',descripcion,
        'anulado',anulado,
        'version',version,
        'motivo',motivo)
FROM Prestamo
UNION ALL
SELECT 'PagoPrestamo',id_pago_prestamo,version,
    json_object('id_pago_prestamo',id_pago_prestamo,
        'id_prestamo',id_prestamo,
        'id_cuenta',id_cuenta,
        'id_metodo',id_metodo,
        'fecha_pago',fecha_pago,
        'capital_pagado_centimos',capital_pagado_centimos,
        'interes_pagado_centimos',interes_pagado_centimos,
        'otros_costos_centimos',otros_costos_centimos,
        'observacion',observacion,
        'anulado',anulado,
        'version',version,
        'motivo',motivo)
FROM PagoPrestamo
UNION ALL
SELECT 'RegistroServicio',id_pago_suscripcion,version,
    json_object('id_pago_suscripcion',id_pago_suscripcion,
        'id_suscripcion',id_suscripcion,
        'id_movimiento',id_movimiento,
        'periodo',periodo,
        'vencimiento',vencimiento,
        'siguiente',siguiente,
        'anulada',anulada,
        'version',version,
        'motivo',motivo)
FROM RegistroServicio;
CREATE TRIGGER TR_Baja_Validar BEFORE INSERT ON BajaFinanciera
WHEN NOT EXISTS(SELECT 1 FROM VW_OrigenBaja
    WHERE entidad=NEW.entidad AND registro=NEW.registro AND version=NEW.version AND anterior=NEW.anterior)
BEGIN SELECT RAISE(ABORT,'Registro cambiado o inexistente'); END;

DROP TRIGGER TR_Movimiento_Conservar;
CREATE TRIGGER TR_Movimiento_Conservar5 BEFORE DELETE ON Movimiento
WHEN NOT EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Movimiento' AND registro=OLD.id_movimiento AND version=OLD.version)
BEGIN SELECT RAISE(ABORT,'Se requiere baja auditada'); END;
CREATE TRIGGER TR_Movimiento_Baja AFTER INSERT ON BajaFinanciera WHEN NEW.entidad='Movimiento'
BEGIN
    DELETE FROM Movimiento WHERE id_movimiento=NEW.registro AND version=NEW.version;
    SELECT RAISE(ABORT,'Conflicto de baja') WHERE changes()<>1;
END;
CREATE TRIGGER TR_Movimiento_NoReutilizar AFTER INSERT ON Movimiento
WHEN EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Movimiento' AND registro=NEW.id_movimiento)
BEGIN SELECT RAISE(ABORT,'Identidad histórica reservada'); END;

DROP TRIGGER TR_Transferencia_Conservar;
CREATE TRIGGER TR_Transferencia_Conservar5 BEFORE DELETE ON Transferencia
WHEN NOT EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Transferencia' AND registro=OLD.id_transferencia AND version=OLD.version)
BEGIN SELECT RAISE(ABORT,'Se requiere baja auditada'); END;
CREATE TRIGGER TR_Transferencia_Baja AFTER INSERT ON BajaFinanciera WHEN NEW.entidad='Transferencia'
BEGIN
    DELETE FROM Transferencia WHERE id_transferencia=NEW.registro AND version=NEW.version;
    SELECT RAISE(ABORT,'Conflicto de baja') WHERE changes()<>1;
END;
CREATE TRIGGER TR_Transferencia_NoReutilizar AFTER INSERT ON Transferencia
WHEN EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Transferencia' AND registro=NEW.id_transferencia)
BEGIN SELECT RAISE(ABORT,'Identidad histórica reservada'); END;

DROP TRIGGER TR_Prestamo_Conservar4;
CREATE TRIGGER TR_Prestamo_Conservar5 BEFORE DELETE ON Prestamo
WHEN NOT EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Prestamo' AND registro=OLD.id_prestamo AND version=OLD.version)
BEGIN SELECT RAISE(ABORT,'Se requiere baja auditada'); END;
CREATE TRIGGER TR_Prestamo_Baja AFTER INSERT ON BajaFinanciera WHEN NEW.entidad='Prestamo'
BEGIN
    DELETE FROM Prestamo WHERE id_prestamo=NEW.registro AND version=NEW.version;
    SELECT RAISE(ABORT,'Conflicto de baja') WHERE changes()<>1;
END;
CREATE TRIGGER TR_Prestamo_NoReutilizar AFTER INSERT ON Prestamo
WHEN EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='Prestamo' AND registro=NEW.id_prestamo)
BEGIN SELECT RAISE(ABORT,'Identidad histórica reservada'); END;

DROP TRIGGER TR_PagoPrestamo_Conservar4;
CREATE TRIGGER TR_PagoPrestamo_Conservar5 BEFORE DELETE ON PagoPrestamo
WHEN NOT EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='PagoPrestamo' AND registro=OLD.id_pago_prestamo AND version=OLD.version)
BEGIN SELECT RAISE(ABORT,'Se requiere baja auditada'); END;
CREATE TRIGGER TR_PagoPrestamo_Baja AFTER INSERT ON BajaFinanciera WHEN NEW.entidad='PagoPrestamo'
BEGIN
    DELETE FROM PagoPrestamo WHERE id_pago_prestamo=NEW.registro AND version=NEW.version;
    SELECT RAISE(ABORT,'Conflicto de baja') WHERE changes()<>1;
END;
CREATE TRIGGER TR_PagoPrestamo_NoReutilizar AFTER INSERT ON PagoPrestamo
WHEN EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='PagoPrestamo' AND registro=NEW.id_pago_prestamo)
BEGIN SELECT RAISE(ABORT,'Identidad histórica reservada'); END;

DROP TRIGGER TR_RegistroServicio_Conservar4;
CREATE TRIGGER TR_RegistroServicio_Conservar5 BEFORE DELETE ON RegistroServicio
WHEN NOT EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='RegistroServicio' AND registro=OLD.id_pago_suscripcion AND version=OLD.version)
BEGIN SELECT RAISE(ABORT,'Se requiere baja auditada'); END;
CREATE TRIGGER TR_RegistroServicio_Baja AFTER INSERT ON BajaFinanciera WHEN NEW.entidad='RegistroServicio'
BEGIN
    DELETE FROM RegistroServicio WHERE id_pago_suscripcion=NEW.registro AND version=NEW.version;
    SELECT RAISE(ABORT,'Conflicto de baja') WHERE changes()<>1;
END;
CREATE TRIGGER TR_RegistroServicio_NoReutilizar AFTER INSERT ON RegistroServicio
WHEN EXISTS(SELECT 1 FROM BajaFinanciera WHERE entidad='RegistroServicio' AND registro=NEW.id_pago_suscripcion)
BEGIN SELECT RAISE(ABORT,'Identidad histórica reservada'); END;

-- Contador monótono incluso tras eliminar un abono. Evita volver a una revisión anterior.
CREATE VIEW VW_RevisionAbonos AS
SELECT id_prestamo,sum(pasos) revision FROM (
    SELECT id_prestamo,1+version pasos FROM PagoPrestamo
    UNION ALL
    SELECT json_extract(anterior,'$.id_prestamo'),2+version FROM BajaFinanciera WHERE entidad='PagoPrestamo'
) GROUP BY id_prestamo;
PRAGMA user_version=5;
COMMIT;
