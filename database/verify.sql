-- Verificación de instalaciones V3. Ejecutar en modo de lectura.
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
SELECT 'PagoPrestamo', COUNT(*) FROM PagoPrestamo;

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
