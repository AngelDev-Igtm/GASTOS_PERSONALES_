# Reglas de negocio

| ID | Regla y motivo | Validación en SQLite | Trabajo en C# |
|---|---|---|---|
| RN-001 | Un titular local simplifica propiedad y acceso | Usuario restringe su PK a 1 | Alta y autenticación con PBKDF2 |
| RN-002 | Cada céntimo debe ser exacto | INTEGER en tablas STRICT; los movimientos y traspasos exigen monto positivo | ConversorMonetario valida decimal y rango Int64 |
| RN-003 | La categoría determina el sentido del movimiento | FK compuesta categoría/tipo; categoría impide el cambio de tipo | Selector filtrado y comprobación al escribir |
| RN-004 | Una cuenta debe existir y estar abierta en la fecha | Triggers comprueban titular y fechas de apertura | Presentar errores antes de guardar |
| RN-005 | Las transferencias redistribuyen fondos | Origen distinto de destino, dos cuentas del titular; saldo suma/resta el traspaso | Registrar la operación una sola vez |
| RN-006 | El capital recibido aumenta efectivo y deuda | Saldo incluye desembolso; flujo excluye principal recibido y amortizado | Mostrar deuda separada de ingresos |
| RN-007 | Interés y costos pagados representan gasto financiero | La vista de flujo incorpora ambos; los pagos acumulados se limitan por componente | Mostrar desglose |
| RN-008 | Un cargo de suscripción cuenta una vez | Movimiento único y par suscripción/período único; triggers exigen gasto compatible | Vincular alta del movimiento y del pago en una transacción |
| RN-009 | El presupuesto limita una categoría de gasto por mes | Unicidad usuario/categoría/período y triggers de categoría de gasto | Comparar ejecución con límite |
| RN-010 | Los saldos se derivan de operaciones | Vista combina saldo inicial, movimientos, transferencias y préstamos; la apertura queda protegida tras operar | Cuentas consulta VW_SaldoCuenta |
| RN-011 | Los pagos deben preservar historia | Se lee el importe del movimiento y se protegen ciertas identidades; el precio vigente puede cambiar | Acordar rectificación trazable del importe o fecha del movimiento vinculado (FIN-01) |
| RN-012 | Un fallo no debe dividir una operación relacionada | Scripts con transacciones; FK por conexión | Transacción compartida por las escrituras de cada operación |
| RN-013 | Proteger las credenciales locales | Usuario exige hash y salt de texto no vacíos e iteraciones positivas. El esquema solo valida estos campos | PasswordHasher genera salt de 16 bytes y deriva 32 bytes con PBKDF2-HMAC-SHA256 y 600 000 iteraciones |
| RN-014 | Aislar datos privados y entradas del usuario | Las FK exigen activación por conexión; el esquema admite parámetros para los valores de las operaciones | UsuarioRepository usa parámetros. Las pruebas usan bases sintéticas. Los permisos de Windows protegen los archivos de datos y respaldo |

## Aplicación de las reglas del día 3

- RN-015. Saldo inicial no negativo. Cada salida debe estar cubierta al escribir. Se verifica el saldo resultante antes de confirmar. Las transferencias exigen dos cuentas activas propias y conservan el total.
- RN-016. Fecha local hasta hoy, nunca anterior a la apertura. Provisionalmente se rechaza una operación anterior a la última de cualquiera de las cuentas afectadas. Se permiten varias en una misma fecha. Las rectificaciones siguen RN-020.
- RN-017. La baja conserva las referencias y el nombre reservado según la unicidad de SQLite. La categoría conserva su tipo. Se comprueba la actividad al registrar operaciones. Las nuevas bajas de cuentas exigen saldo cero. Se permite reactivar cuentas heredadas con fondos.
- RN-018. Los importes de entrada se expresan en soles sin miles. El formulario acepta punto o coma y hasta dos decimales. Se rechazan fracciones de céntimo y desbordamientos sin redondear.

- RN-019. Solo se borra físicamente una referencia sin dependencias financieras, incluidas las conservadas por auditoría. Las cuentas deben estar a cero. Se puede corregir saldo inicial y apertura únicamente sin historial financiero.
- RN-020. Una rectificación conserva el identificador y sustituye el efecto de la revisión previa. Se reconstruyen las cuentas anteriores y nuevas por fecha y secuencia. En fechas heredadas se prueban primero los débitos sin orden conocido. Un saldo intermedio negativo impide confirmar.
- RN-021. Una anulación es definitiva. Las vistas omiten su efecto y el listado conserva la operación. No se puede rectificar ni anular directamente un pago de suscripción.
- RN-022. Rectificación y anulación requieren motivo, versión actual, sesión y cuentas activas. Cambios y auditoría se confirman juntos. Cada movimiento conserva el nombre del método de pago conocido al registrar o migrar.

## Lectura financiera de una operación

En un gasto se almacena el importe positivo en céntimos y la categoría de tipo GASTO determina su signo en el saldo. Un presupuesto registra un límite de planificación: el esquema comprueba categoría y período, y el control de ejecución frente al límite queda para la aplicación. En un préstamo, un pago de 400 céntimos de capital, 30 de interés y 10 de costos reduce la cuenta en 440 y genera 40 de gasto financiero. El caso FI-09 comprueba esa separación. [Matriz de pruebas](07-Pruebas.md)
