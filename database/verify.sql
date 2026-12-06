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