-- V3 a V4. El inicializador bloquea, respalda y verifica antes de confirmar.
PRAGMA foreign_keys=ON;
BEGIN IMMEDIATE;
CREATE TEMP TABLE _origen4 (ok INTEGER NOT NULL CHECK(ok=1));
INSERT OR ROLLBACK INTO _origen4 SELECT (SELECT user_version FROM pragma_user_version)=3
    AND (SELECT foreign_keys FROM pragma_foreign_keys)=1;
DROP TABLE _origen4;

-- PagoSuscripcion sigue siendo el enlace vigente que protege el movimiento.
CREATE TABLE RegistroServicio (
    id_pago_suscripcion INTEGER PRIMARY KEY,
    id_suscripcion INTEGER NOT NULL REFERENCES Suscripcion(id_suscripcion),
    id_movimiento INTEGER NOT NULL UNIQUE REFERENCES Movimiento(id_movimiento),
    periodo TEXT NOT NULL CHECK(length(periodo)=7 AND strftime('%Y-%m',periodo||'-01') IS periodo),
    vencimiento TEXT,
    siguiente TEXT,
    anulada INTEGER NOT NULL DEFAULT 0 CHECK(anulada IN (0,1)),
    version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0),
    motivo TEXT,
    -- El enlace puede retirarse durante la corrección, nunca al confirmar un pago vigente.
    enlace INTEGER GENERATED ALWAYS AS (CASE WHEN anulada=0 THEN id_pago_suscripcion END) VIRTUAL
        REFERENCES PagoSuscripcion(id_pago_suscripcion) DEFERRABLE INITIALLY DEFERRED,
    CHECK ((vencimiento IS NULL AND siguiente IS NULL) OR
        (vencimiento IS NOT NULL AND siguiente IS NOT NULL AND siguiente>vencimiento
         AND strftime('%Y-%m',vencimiento) IS periodo AND date(siguiente,'+0 days') IS siguiente))
) STRICT;
INSERT INTO RegistroServicio(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo)
    SELECT id_pago_suscripcion,id_suscripcion,id_movimiento,periodo FROM PagoSuscripcion;
CREATE UNIQUE INDEX IX_Servicio_Periodo ON RegistroServicio(id_suscripcion,periodo) WHERE anulada=0;

CREATE TABLE RevisionPlan (
    id INTEGER PRIMARY KEY,
    id_usuario INTEGER NOT NULL REFERENCES Usuario(id_usuario),
    entidad TEXT NOT NULL,
    registro INTEGER NOT NULL,
    version INTEGER NOT NULL,
    accion TEXT NOT NULL,
    motivo TEXT NOT NULL CHECK(length(trim(motivo)) BETWEEN 1 AND 250),
    fecha_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    anterior TEXT CHECK(json_valid(anterior)),
    posterior TEXT CHECK(posterior IS NULL OR json_valid(posterior)),
    cuenta_anterior INTEGER REFERENCES Cuenta(id_cuenta),
    metodo_anterior INTEGER REFERENCES MetodoPago(id_metodo),
    UNIQUE(entidad,registro,version)
) STRICT;
CREATE TRIGGER TR_RevisionPlan_Update BEFORE UPDATE ON RevisionPlan BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;
CREATE TRIGGER TR_RevisionPlan_Delete BEFORE DELETE ON RevisionPlan BEGIN SELECT RAISE(ABORT,'Historial protegido'); END;

ALTER TABLE Presupuesto ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE Presupuesto ADD COLUMN motivo TEXT;
CREATE TRIGGER TR_Presupuesto_Version4 BEFORE UPDATE ON Presupuesto
WHEN NEW.id_presupuesto<>OLD.id_presupuesto OR NEW.version<>OLD.version+1
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR OLD.id_categoria<>NEW.id_categoria
BEGIN SELECT RAISE(ABORT,'Revision incompatible'); END;
CREATE TRIGGER TR_Presupuesto_Auditar4 AFTER UPDATE ON Presupuesto
BEGIN
    INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior,posterior,cuenta_anterior,metodo_anterior)
    VALUES(1,'Presupuesto',OLD.id_presupuesto,NEW.version,'EDITAR',NEW.motivo,
        json_object('id_presupuesto',OLD.id_presupuesto,
            'id_usuario',OLD.id_usuario,
            'id_categoria',OLD.id_categoria,
            'periodo',OLD.periodo,
            'limite_centimos',OLD.limite_centimos,
            'version',OLD.version),
        json_object('id_presupuesto',NEW.id_presupuesto,
            'id_usuario',NEW.id_usuario,
            'id_categoria',NEW.id_categoria,
            'periodo',NEW.periodo,
            'limite_centimos',NEW.limite_centimos,
            'version',NEW.version),NULL,NULL);
END;
CREATE TRIGGER TR_Presupuesto_Retirar4 BEFORE DELETE ON Presupuesto
WHEN NOT EXISTS(SELECT 1 FROM RevisionPlan WHERE entidad='Presupuesto' AND registro=OLD.id_presupuesto
    AND id_usuario=OLD.id_usuario AND version=OLD.version+1 AND accion='ELIMINAR')
BEGIN SELECT RAISE(ABORT,'Se requiere evidencia para retirar el registro'); END;
ALTER TABLE Suscripcion ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE Suscripcion ADD COLUMN motivo TEXT;
ALTER TABLE Suscripcion ADD COLUMN ancla TEXT;
UPDATE Suscripcion SET ancla=proximo_vencimiento;
CREATE TRIGGER TR_Suscripcion_Version4 BEFORE UPDATE ON Suscripcion
WHEN NEW.id_suscripcion<>OLD.id_suscripcion OR NEW.version<>OLD.version+1
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR OLD.id_categoria<>NEW.id_categoria
BEGIN SELECT RAISE(ABORT,'Revision incompatible'); END;
CREATE TRIGGER TR_Suscripcion_Auditar4 AFTER UPDATE ON Suscripcion
BEGIN
    INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior,posterior,cuenta_anterior,metodo_anterior)
    VALUES(1,'Suscripcion',OLD.id_suscripcion,NEW.version,'EDITAR',NEW.motivo,
        json_object('id_suscripcion',OLD.id_suscripcion,
            'id_usuario',OLD.id_usuario,
            'id_categoria',OLD.id_categoria,
            'nombre',OLD.nombre,
            'precio_centimos',OLD.precio_centimos,
            'frecuencia',OLD.frecuencia,
            'fecha_inicio',OLD.fecha_inicio,
            'proximo_vencimiento',OLD.proximo_vencimiento,
            'descripcion',OLD.descripcion,
            'estado',OLD.estado,
            'ancla',OLD.ancla,
            'version',OLD.version),
        json_object('id_suscripcion',NEW.id_suscripcion,
            'id_usuario',NEW.id_usuario,
            'id_categoria',NEW.id_categoria,
            'nombre',NEW.nombre,
            'precio_centimos',NEW.precio_centimos,
            'frecuencia',NEW.frecuencia,
            'fecha_inicio',NEW.fecha_inicio,
            'proximo_vencimiento',NEW.proximo_vencimiento,
            'descripcion',NEW.descripcion,
            'estado',NEW.estado,
            'ancla',NEW.ancla,
            'version',NEW.version),NULL,NULL);
END;
CREATE TRIGGER TR_Suscripcion_Retirar4 BEFORE DELETE ON Suscripcion
WHEN NOT EXISTS(SELECT 1 FROM RevisionPlan WHERE entidad='Suscripcion' AND registro=OLD.id_suscripcion
    AND id_usuario=OLD.id_usuario AND version=OLD.version+1 AND accion='ELIMINAR')
BEGIN SELECT RAISE(ABORT,'Se requiere evidencia para retirar el registro'); END;
ALTER TABLE Prestamo ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE Prestamo ADD COLUMN motivo TEXT;
ALTER TABLE Prestamo ADD COLUMN anulado INTEGER NOT NULL DEFAULT 0 CHECK(anulado IN (0,1));
CREATE TRIGGER TR_Prestamo_Version4 BEFORE UPDATE ON Prestamo
WHEN NEW.id_prestamo<>OLD.id_prestamo OR NEW.version<>OLD.version+1
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR OLD.anulado=1 OR (NEW.anulado=1 AND (NEW.id_prestamo IS NOT OLD.id_prestamo
        OR NEW.id_usuario IS NOT OLD.id_usuario
        OR NEW.id_cuenta IS NOT OLD.id_cuenta
        OR NEW.entidad IS NOT OLD.entidad
        OR NEW.capital_centimos IS NOT OLD.capital_centimos
        OR NEW.interes_total_centimos IS NOT OLD.interes_total_centimos
        OR NEW.otros_costos_centimos IS NOT OLD.otros_costos_centimos
        OR NEW.fecha_desembolso IS NOT OLD.fecha_desembolso
        OR NEW.fecha_vencimiento IS NOT OLD.fecha_vencimiento
        OR NEW.numero_cuotas IS NOT OLD.numero_cuotas
        OR NEW.descripcion IS NOT OLD.descripcion))
    OR (NEW.anulado=1 AND EXISTS(SELECT 1 FROM PagoPrestamo WHERE id_prestamo=OLD.id_prestamo AND anulado=0))
BEGIN SELECT RAISE(ABORT,'Revision incompatible'); END;
CREATE TRIGGER TR_Prestamo_Auditar4 AFTER UPDATE ON Prestamo
BEGIN
    INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior,posterior,cuenta_anterior,metodo_anterior)
    VALUES(1,'Prestamo',OLD.id_prestamo,NEW.version,CASE NEW.anulado WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.motivo,
        json_object('id_prestamo',OLD.id_prestamo,
            'id_usuario',OLD.id_usuario,
            'id_cuenta',OLD.id_cuenta,
            'entidad',OLD.entidad,
            'capital_centimos',OLD.capital_centimos,
            'interes_total_centimos',OLD.interes_total_centimos,
            'otros_costos_centimos',OLD.otros_costos_centimos,
            'fecha_desembolso',OLD.fecha_desembolso,
            'fecha_vencimiento',OLD.fecha_vencimiento,
            'numero_cuotas',OLD.numero_cuotas,
            'descripcion',OLD.descripcion,
            'anulado',OLD.anulado,
            'version',OLD.version),
        json_object('id_prestamo',NEW.id_prestamo,
            'id_usuario',NEW.id_usuario,
            'id_cuenta',NEW.id_cuenta,
            'entidad',NEW.entidad,
            'capital_centimos',NEW.capital_centimos,
            'interes_total_centimos',NEW.interes_total_centimos,
            'otros_costos_centimos',NEW.otros_costos_centimos,
            'fecha_desembolso',NEW.fecha_desembolso,
            'fecha_vencimiento',NEW.fecha_vencimiento,
            'numero_cuotas',NEW.numero_cuotas,
            'descripcion',NEW.descripcion,
            'anulado',NEW.anulado,
            'version',NEW.version),OLD.id_cuenta,NULL);
END;
CREATE TRIGGER TR_Prestamo_Conservar4 BEFORE DELETE ON Prestamo
BEGIN SELECT RAISE(ABORT,'Historial financiero protegido'); END;
ALTER TABLE PagoPrestamo ADD COLUMN version INTEGER NOT NULL DEFAULT 0 CHECK(version>=0);
ALTER TABLE PagoPrestamo ADD COLUMN motivo TEXT;
ALTER TABLE PagoPrestamo ADD COLUMN anulado INTEGER NOT NULL DEFAULT 0 CHECK(anulado IN (0,1));
CREATE TRIGGER TR_PagoPrestamo_Version4 BEFORE UPDATE ON PagoPrestamo
WHEN NEW.id_pago_prestamo<>OLD.id_pago_prestamo OR NEW.version<>OLD.version+1
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR OLD.anulado=1 OR (NEW.anulado=1 AND (NEW.id_pago_prestamo IS NOT OLD.id_pago_prestamo
        OR NEW.id_prestamo IS NOT OLD.id_prestamo
        OR NEW.id_cuenta IS NOT OLD.id_cuenta
        OR NEW.id_metodo IS NOT OLD.id_metodo
        OR NEW.fecha_pago IS NOT OLD.fecha_pago
        OR NEW.capital_pagado_centimos IS NOT OLD.capital_pagado_centimos
        OR NEW.interes_pagado_centimos IS NOT OLD.interes_pagado_centimos
        OR NEW.otros_costos_centimos IS NOT OLD.otros_costos_centimos
        OR NEW.observacion IS NOT OLD.observacion)) OR OLD.id_prestamo<>NEW.id_prestamo
BEGIN SELECT RAISE(ABORT,'Revision incompatible'); END;
CREATE TRIGGER TR_PagoPrestamo_Auditar4 AFTER UPDATE ON PagoPrestamo
BEGIN
    INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior,posterior,cuenta_anterior,metodo_anterior)
    VALUES(1,'PagoPrestamo',OLD.id_pago_prestamo,NEW.version,CASE NEW.anulado WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.motivo,
        json_object('id_pago_prestamo',OLD.id_pago_prestamo,
            'id_prestamo',OLD.id_prestamo,
            'id_cuenta',OLD.id_cuenta,
            'id_metodo',OLD.id_metodo,
            'fecha_pago',OLD.fecha_pago,
            'capital_pagado_centimos',OLD.capital_pagado_centimos,
            'interes_pagado_centimos',OLD.interes_pagado_centimos,
            'otros_costos_centimos',OLD.otros_costos_centimos,
            'observacion',OLD.observacion,
            'anulado',OLD.anulado,
            'version',OLD.version),
        json_object('id_pago_prestamo',NEW.id_pago_prestamo,
            'id_prestamo',NEW.id_prestamo,
            'id_cuenta',NEW.id_cuenta,
            'id_metodo',NEW.id_metodo,
            'fecha_pago',NEW.fecha_pago,
            'capital_pagado_centimos',NEW.capital_pagado_centimos,
            'interes_pagado_centimos',NEW.interes_pagado_centimos,
            'otros_costos_centimos',NEW.otros_costos_centimos,
            'observacion',NEW.observacion,
            'anulado',NEW.anulado,
            'version',NEW.version),OLD.id_cuenta,OLD.id_metodo);
END;
CREATE TRIGGER TR_PagoPrestamo_Conservar4 BEFORE DELETE ON PagoPrestamo
BEGIN SELECT RAISE(ABORT,'Historial financiero protegido'); END;
CREATE TRIGGER TR_RegistroServicio_Version4 BEFORE UPDATE ON RegistroServicio
WHEN NEW.periodo<>OLD.periodo OR NEW.vencimiento IS NOT OLD.vencimiento OR NEW.siguiente IS NOT OLD.siguiente
    OR NEW.anulada<>(SELECT anulada FROM Movimiento WHERE id_movimiento=OLD.id_movimiento)
    OR NEW.id_pago_suscripcion<>OLD.id_pago_suscripcion OR NEW.version<>OLD.version+1
    OR NEW.motivo IS NULL OR length(trim(NEW.motivo)) NOT BETWEEN 1 AND 250
    OR OLD.anulada=1 OR (NEW.anulada=1 AND (NEW.id_pago_suscripcion IS NOT OLD.id_pago_suscripcion
        OR NEW.id_suscripcion IS NOT OLD.id_suscripcion
        OR NEW.id_movimiento IS NOT OLD.id_movimiento
        OR NEW.periodo IS NOT OLD.periodo
        OR NEW.vencimiento IS NOT OLD.vencimiento
        OR NEW.siguiente IS NOT OLD.siguiente)) OR NEW.id_movimiento<>OLD.id_movimiento OR NEW.id_suscripcion<>OLD.id_suscripcion
BEGIN SELECT RAISE(ABORT,'Revision incompatible'); END;
CREATE TRIGGER TR_RegistroServicio_Auditar4 AFTER UPDATE ON RegistroServicio
BEGIN
    INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior,posterior,cuenta_anterior,metodo_anterior)
    VALUES(1,'RegistroServicio',OLD.id_pago_suscripcion,NEW.version,CASE NEW.anulada WHEN 1 THEN 'ANULAR' ELSE 'RECTIFICAR' END,NEW.motivo,
        json_object('id_pago_suscripcion',OLD.id_pago_suscripcion,
            'id_suscripcion',OLD.id_suscripcion,
            'id_movimiento',OLD.id_movimiento,
            'periodo',OLD.periodo,
            'vencimiento',OLD.vencimiento,
            'siguiente',OLD.siguiente,
            'anulada',OLD.anulada,
            'version',OLD.version),
        json_object('id_pago_suscripcion',NEW.id_pago_suscripcion,
            'id_suscripcion',NEW.id_suscripcion,
            'id_movimiento',NEW.id_movimiento,
            'periodo',NEW.periodo,
            'vencimiento',NEW.vencimiento,
            'siguiente',NEW.siguiente,
            'anulada',NEW.anulada,
            'version',NEW.version),NULL,NULL);
END;
CREATE TRIGGER TR_RegistroServicio_Conservar4 BEFORE DELETE ON RegistroServicio
BEGIN SELECT RAISE(ABORT,'Historial financiero protegido'); END;

CREATE TRIGGER TR_EnlaceServicio AFTER INSERT ON PagoSuscripcion
BEGIN
    INSERT INTO RegistroServicio(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo)
    SELECT NEW.id_pago_suscripcion,NEW.id_suscripcion,NEW.id_movimiento,NEW.periodo
    WHERE NOT EXISTS(SELECT 1 FROM RegistroServicio WHERE id_pago_suscripcion=NEW.id_pago_suscripcion);
    SELECT RAISE(ABORT,'El pago no coincide con el historial') WHERE NOT EXISTS(
        SELECT 1 FROM RegistroServicio WHERE id_pago_suscripcion=NEW.id_pago_suscripcion AND anulada=0
        AND id_suscripcion=NEW.id_suscripcion AND id_movimiento=NEW.id_movimiento AND periodo=NEW.periodo);
END;
CREATE TRIGGER TR_EnlaceServicio_Update BEFORE UPDATE ON PagoSuscripcion
BEGIN SELECT RAISE(ABORT,'Use el flujo coordinado'); END;

-- Mismas validaciones de titular, fechas y componentes de V2 aplicadas a pagos vigentes.
DROP TRIGGER TR_PagoPrestamo_Insert;
DROP TRIGGER TR_PagoPrestamo_Update;
CREATE TRIGGER TR_PagoPrestamo_Insert
BEFORE INSERT ON PagoPrestamo
FOR EACH ROW
WHEN NOT EXISTS (
    SELECT 1
    FROM Prestamo p
    JOIN Cuenta c
        ON c.id_usuario = p.id_usuario
    WHERE p.id_prestamo = NEW.id_prestamo AND p.anulado=0
      AND c.id_cuenta = NEW.id_cuenta
      AND NEW.fecha_pago >= p.fecha_desembolso
      AND NEW.fecha_pago >= c.fecha_apertura

      AND NEW.capital_pagado_centimos + COALESCE(
          (
              SELECT SUM(capital_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
          ), 0
      ) <= p.capital_centimos

      AND NEW.interes_pagado_centimos + COALESCE(
          (
              SELECT SUM(interes_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
          ), 0
      ) <= p.interes_total_centimos

      AND NEW.otros_costos_centimos + COALESCE(
          (
              SELECT SUM(otros_costos_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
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
    WHERE p.id_prestamo = NEW.id_prestamo AND p.anulado=0
      AND c.id_cuenta = NEW.id_cuenta
      AND NEW.fecha_pago >= p.fecha_desembolso
      AND NEW.fecha_pago >= c.fecha_apertura

      AND NEW.capital_pagado_centimos + COALESCE(
          (
              SELECT SUM(capital_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
                AND id_pago_prestamo <> OLD.id_pago_prestamo
          ), 0
      ) <= p.capital_centimos

      AND NEW.interes_pagado_centimos + COALESCE(
          (
              SELECT SUM(interes_pagado_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
                AND id_pago_prestamo <> OLD.id_pago_prestamo
          ), 0
      ) <= p.interes_total_centimos

      AND NEW.otros_costos_centimos + COALESCE(
          (
              SELECT SUM(otros_costos_centimos)
              FROM PagoPrestamo
              WHERE id_prestamo = NEW.id_prestamo AND anulado=0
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

DROP VIEW VW_DeudaPendiente;
DROP VIEW VW_FlujoIngresosGastos;
DROP VIEW VW_SaldoCuenta;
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
   AND a.anulado=0
WHERE p.anulado=0
GROUP BY p.id_prestamo;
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
WHERE p.anulado=0 AND a.anulado=0 AND a.interes_pagado_centimos
    + a.otros_costos_centimos > 0;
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
        WHERE anulado=0 AND id_cuenta = c.id_cuenta
    ), 0)

    - COALESCE((
        SELECT SUM(
            capital_pagado_centimos
            + interes_pagado_centimos
            + otros_costos_centimos
        )
        FROM PagoPrestamo
        WHERE anulado=0 AND id_cuenta = c.id_cuenta
    ), 0)

    AS saldo_centimos

FROM Cuenta c;


DROP VIEW VW_Dependencia;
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

PRAGMA user_version=4;
COMMIT;
