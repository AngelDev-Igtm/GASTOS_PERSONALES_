PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

INSERT INTO Categoria (nombre, tipo)
VALUES
    ('Alimentación', 'GASTO'),
    ('Universidad', 'GASTO'),
    ('Materiales de estudio', 'GASTO'),
    ('Tecnología', 'GASTO'),
    ('Gimnasio', 'GASTO'),
    ('Suplementos deportivos', 'GASTO'),
    ('Salud', 'GASTO'),
    ('Cuidado personal', 'GASTO'),
    ('Vestimenta', 'GASTO'),
    ('Calzado', 'GASTO'),
    ('Entretenimiento', 'GASTO'),
    ('Salidas con amigos', 'GASTO'),
    ('Cine', 'GASTO'),
    ('Suscripciones', 'GASTO'),
    ('Internet', 'GASTO'),
    ('Telefonía', 'GASTO'),
    ('Regalos', 'GASTO'),
    ('Compras personales', 'GASTO'),
    ('Transporte', 'GASTO'),
    ('Servicios', 'GASTO'),
    ('Otros gastos', 'GASTO')
ON CONFLICT (nombre, tipo) DO NOTHING;

INSERT INTO Categoria (nombre, tipo)
VALUES
    ('Apoyo familiar', 'INGRESO'),
    ('Propinas', 'INGRESO'),
    ('Trabajos independientes', 'INGRESO'),
    ('Intereses bancarios', 'INGRESO'),
    ('Otros ingresos', 'INGRESO')
ON CONFLICT (nombre, tipo) DO NOTHING;

INSERT INTO MetodoPago (nombre)
VALUES
    ('Efectivo'),
    ('Yape'),
    ('Plin'),
    ('Tarjeta de débito'),
    ('Transferencia bancaria')
ON CONFLICT (nombre) DO NOTHING;

INSERT INTO Configuracion (clave, valor)
VALUES
    ('moneda', 'PEN'),
    ('idioma', 'es-PE'),
    ('tema', 'oscuro'),
    ('version_aplicacion', '1.0.0')
ON CONFLICT (clave) DO NOTHING;

COMMIT;