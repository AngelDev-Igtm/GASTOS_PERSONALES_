-- Verificación de instalaciones V4. Ejecutar en modo de lectura.
-- Version del esquema

PRAGMA user_version;

-- Version de SQLite

SELECT sqlite_version() AS VersionSQLite;

-- Estado de claves foraneas

PRAGMA foreign_keys;

-- Integridad estructural

PRAGMA integrity_check;

-- Integridad referencial

PRAGMA foreign_key_check;

-- Cantidad de objetos

SELECT
    type AS Tipo,
    COUNT(*) AS Cantidad
FROM sqlite_master
WHERE type IN ('table', 'index', 'trigger', 'view')
AND name NOT LIKE 'sqlite_%'
GROUP BY type
ORDER BY type;

-- Objetos existentes

SELECT
    type AS Tipo,
    name AS Nombre,
    tbl_name AS Tabla
FROM sqlite_master
WHERE name NOT LIKE 'sqlite_%'
AND sql IS NOT NULL
ORDER BY type, name;

-- Cantidad de registros

SELECT 'Usuario' AS Tabla, COUNT(*) AS Registros
FROM Usuario

UNION ALL
SELECT 'Categoria', COUNT(*) FROM Categoria

UNION ALL
SELECT 'MetodoPago', COUNT(*) FROM MetodoPago

UNION ALL
SELECT 'Movimiento', COUNT(*) FROM Movimiento

UNION ALL
SELECT 'Presupuesto', COUNT(*) FROM Presupuesto

UNION ALL
SELECT 'Configuracion', COUNT(*) FROM Configuracion

UNION ALL
SELECT 'Cuenta', COUNT(*) FROM Cuenta

UNION ALL
SELECT 'Transferencia', COUNT(*) FROM Transferencia

UNION ALL
SELECT 'Suscripcion', COUNT(*) FROM Suscripcion

UNION ALL
SELECT 'PagoSuscripcion', COUNT(*) FROM PagoSuscripcion

UNION ALL
SELECT 'Prestamo', COUNT(*) FROM Prestamo

UNION ALL
SELECT 'PagoPrestamo', COUNT(*) FROM PagoPrestamo
UNION ALL SELECT 'RegistroServicio',COUNT(*) FROM RegistroServicio
UNION ALL SELECT 'RevisionPlan',COUNT(*) FROM RevisionPlan
UNION ALL SELECT 'CambioCatalogo',COUNT(*) FROM CambioCatalogo
UNION ALL SELECT 'OrdenFinanciero',COUNT(*) FROM OrdenFinanciero
UNION ALL SELECT 'AuditoriaFinanciera',COUNT(*) FROM AuditoriaFinanciera;

-- Categorias por tipo

SELECT tipo, COUNT(*) AS Cantidad
FROM Categoria
GROUP BY tipo;

-- Metodos de pago

SELECT * FROM MetodoPago;

-- Configuracion

SELECT * FROM Configuracion;

-- Estructura y relaciones

PRAGMA table_info(Movimiento);

PRAGMA foreign_key_list(Movimiento);

-- Verificacion de vistas

SELECT * FROM VW_SaldoCuenta;

SELECT * FROM VW_DeudaPendiente;

SELECT * FROM VW_PagosSuscripcion;

SELECT * FROM VW_FlujoIngresosGastos;

-- Si todo es coherente las siguientes consultas devuelven cero filas.
SELECT 'Movimiento' AS entidad, id_movimiento AS registro FROM Movimiento m
WHERE version<>(SELECT count(*) FROM AuditoriaFinanciera a WHERE a.id_movimiento=m.id_movimiento)
UNION ALL
SELECT 'Transferencia', id_transferencia FROM Transferencia t
WHERE version<>(SELECT count(*) FROM AuditoriaFinanciera a WHERE a.id_transferencia=t.id_transferencia);

SELECT id_cuenta FROM VW_SaldoCuenta
WHERE typeof(saldo_centimos)<>'integer' OR saldo_centimos<0;

SELECT id_pago_suscripcion FROM PagoSuscripcion p
JOIN Movimiento m USING(id_movimiento) WHERE m.anulada=1;

SELECT entidad, registro FROM VW_Dependencia
WHERE (entidad='Cuenta' AND registro NOT IN (SELECT id_cuenta FROM Cuenta))
   OR (entidad='Categoria' AND registro NOT IN (SELECT id_categoria FROM Categoria))
   OR (entidad='MetodoPago' AND registro NOT IN (SELECT id_metodo FROM MetodoPago));


SELECT r.id_pago_suscripcion FROM RegistroServicio r
JOIN Movimiento m USING(id_movimiento)
JOIN Suscripcion s ON s.id_suscripcion=r.id_suscripcion
LEFT JOIN PagoSuscripcion p ON p.id_pago_suscripcion=r.id_pago_suscripcion
WHERE m.anulada<>r.anulada OR m.tipo<>'GASTO' OR m.id_usuario<>s.id_usuario
   OR m.id_categoria<>s.id_categoria OR (p.id_pago_suscripcion IS NULL)<>r.anulada
   OR p.id_movimiento<>r.id_movimiento OR p.id_suscripcion<>r.id_suscripcion OR p.periodo<>r.periodo;

SELECT p.id_pago_suscripcion FROM PagoSuscripcion p LEFT JOIN RegistroServicio r USING(id_pago_suscripcion)
WHERE r.id_pago_suscripcion IS NULL;

SELECT a.id_pago_prestamo FROM PagoPrestamo a JOIN Prestamo b USING(id_prestamo)
WHERE a.anulado=0 AND b.anulado=1;

SELECT id_prestamo FROM VW_DeudaPendiente
WHERE typeof(total_pendiente_centimos)<>'integer' OR capital_pendiente_centimos<0
   OR interes_pendiente_centimos<0 OR otros_pendientes_centimos<0;

WITH actuales(entidad,registro,version) AS (
    SELECT 'Presupuesto',id_presupuesto,version FROM Presupuesto
    UNION ALL SELECT 'Suscripcion',id_suscripcion,version FROM Suscripcion
    UNION ALL SELECT 'RegistroServicio',id_pago_suscripcion,version FROM RegistroServicio
    UNION ALL SELECT 'Prestamo',id_prestamo,version FROM Prestamo
    UNION ALL SELECT 'PagoPrestamo',id_pago_prestamo,version FROM PagoPrestamo
)
SELECT entidad,registro FROM actuales a WHERE version<>(
    SELECT count(*) FROM RevisionPlan r WHERE r.entidad=a.entidad AND r.registro=a.registro);
