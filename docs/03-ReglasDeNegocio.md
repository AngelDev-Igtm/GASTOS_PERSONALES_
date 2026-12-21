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
| RN-011 | Los pagos deben preservar historia | Se lee el importe del movimiento y se protegen ciertas identidades; el precio vigente puede cambiar | Rectificación coordinada del gasto y del vínculo desde Suscripciones |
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
- RN-021. Una anulación es definitiva. Las vistas omiten su efecto y el listado conserva la operación. Movimientos bloquea la edición directa de un gasto de suscripción.
- RN-022. Rectificación y anulación requieren motivo, versión actual, sesión y cuentas activas. Cambios y auditoría se confirman juntos. Cada movimiento conserva el nombre del método de pago conocido al registrar o migrar.

## Reglas del día 4

- RN-023. Consumo mensual = gastos vigentes de la categoría y mes del movimiento. El saldo presupuestario puede ser negativo. Los gastos financieros sin categoría se incluyen en el flujo general.
- RN-024. El estado cambia a Advertencia al consumir el 80 %, a Agotado en el 100 % exacto y a Excedido por encima. Se compara antes de redondear el porcentaje para mostrarlo.
- RN-025. Solo una suscripción activa admite un pago nuevo para su vencimiento pendiente. Si falta la fecha heredada o ya quedó cubierta, el titular puede indicar expresamente un nuevo mes posterior a los pagos activos heredados. El calendario documentado de un pago vigente permanece protegido. Se mantiene el importe real del movimiento aunque cambie el precio. Pausar y cancelar conservan el historial.
- RN-026. Se avanza uno, tres o doce meses conservando el día de referencia cuando exista. Para deshacer un vencimiento se exige el último pago vigente con fechas demostrables. Solo después puede volver a pagarse ese período.
- RN-027. Cada pago de préstamo requiere componentes no negativos, suma positiva y cobertura individual por la deuda pendiente. Solo los intereses y costos pagados afectan al resultado.
- RN-028. Los desembolsos con historial no admiten cambios de cuenta, capital, intereses, costos o fecha de desembolso. Los pagos vigentes impiden anular el préstamo. Una anulación conserva la operación y exige solvencia histórica.
- RN-029. Posición neta = saldos activos e inactivos menos deuda registrada pendiente. Balance del período = ingresos menos gastos. Los precios previstos y el principal de préstamos se excluyen de ese balance.
- RN-030. Las escrituras financieras se serializan y verifican dentro de la misma transacción. Las revisiones se condicionan a la versión leída y requieren motivo. El pago conserva la versión del contrato. Para un préstamo se comprueba además si entraron pagos, rectificaciones o anulaciones desde la consulta. Si el estado cambió se exige volver a leerlo, incluso cuando el abono parcial aún cabría en la deuda. Se protege el historial incluso cuando el registro deja de estar activo.

## Lectura financiera de una operación

En un gasto se almacena el importe positivo en céntimos y la categoría de tipo GASTO determina su signo en el saldo. Un presupuesto registra un límite de planificación: el esquema comprueba categoría y período, y la aplicación calcula consumo y excedentes. En un préstamo, un pago de 400 céntimos de capital, 30 de interés y 10 de costos reduce la cuenta en 440 y genera 40 de gasto financiero. El caso FI-09 comprueba esa separación. [Matriz de pruebas](07-Pruebas.md)

## Reglas vigentes desde V5

- RN-031. Antes de confirmar una salida, el editor comprueba la operación completa y revierte el ensayo. Al guardar vuelve a validar datos, referencias y saldos. Se rechaza cualquier saldo histórico negativo. Un gasto igual al saldo es admisible.
- RN-032. Eliminar retira la fila operativa. Anular conserva la fila y excluye su efecto. Ninguna acción autoriza una devolución adicional si el efecto ya se había revertido.
- RN-033. Una baja financiera conserva la imagen, identificador, fecha UTC, titular y motivo. La versión debe coincidir. Las identidades eliminadas quedan reservadas. Los movimientos y transferencias conservan sus revisiones previas.
- RN-034. Un pago de servicio solo se retira desde el contrato. Si está vigente, debe acreditar el vencimiento previo y coincidir con el siguiente esperado. El enlace, el gasto, la revisión y el calendario cambian juntos. Las fechas heredadas ausentes no se inventan.
- RN-035. Retirar un abono vigente repone el saldo y los componentes pendientes. El contador de revisiones sigue avanzando incluso si desaparece el abono. Antes de borrar el préstamo se deben resolver todos sus pagos y debe poder retirarse el desembolso.
- RN-036. El cambio de contraseña exige sesión, clave vigente y confirmación. La sustitución está condicionada a las credenciales leídas y cierra la sesión. Restaurar valida las dos credenciales, conserva la vigente y cierra la sesión al terminar.
- RN-037. Una copia manual exige ubicación local, nombre nuevo y validación. La restauración trabaja sobre una copia privada y requiere respaldo preventivo verificado. El detalle operativo está en el [manual](15-ManualDeInstalacion.md).
