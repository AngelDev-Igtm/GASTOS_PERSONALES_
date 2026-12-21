# Manual de usuario de FINANCE

## Registro, inicio y cierre de sesión

1. Abre GASTOS PERSONALES. Al primer inicio, la aplicación crea y verifica su base local. Si ya existe un titular, aparece el inicio de sesión.
2. Para crear la cuenta, introduce un nombre de 3 a 50 caracteres y una contraseña de 15 a 128 unidades UTF-16. Repite la contraseña exactamente, incluidos los espacios. Puedes usar Tab para avanzar y Enter para enviar.
3. Después de crear la cuenta, aparece la pantalla de acceso con la confirmación. Introduce el mismo nombre y contraseña. La casilla de visualización solo afecta a la pantalla actual.
4. Un acceso correcto muestra Inicio, la identidad del titular y la fecha local. Las tarjetas muestran saldos, resultado del mes y deuda. Los módulos disponibles se abren desde el menú lateral.
5. Pulsa **Cerrar sesión** y confirma. Volverás al acceso con los campos sensibles vacíos. Cerrar la ventana activa termina la aplicación.

Un rechazo de credenciales permite volver a intentar después de una espera breve. Si se comunica un problema de almacenamiento, revisa el acceso al directorio de datos y vuelve a intentar. La aplicación admite un solo titular y carece de recuperación de contraseña en esta etapa. Conserva tus credenciales de manera segura.

## Operaciones del día 3

1. En Cuentas indica nombre, tipo, apertura y saldo inicial. Pulsa Registrar. Para editar selecciona una fila y usa Editar y Guardar cambios. Nuevo abandona la edición.
2. En Categorías elige INGRESO o GASTO. En Métodos de pago registra el medio que utilizarás. Desactivar pide confirmación y conserva el historial. Para desactivar una cuenta primero deja su saldo a cero.
3. En Movimientos elige tipo, cuenta, categoría compatible y método activos. Escribe el importe positivo sin miles, la fecha y la descripción. Pulsa Registrar. Para revisar el historial ajusta los filtros y pulsa Actualizar listado. Las fechas marcadas delimitan el período inclusive.
4. En Transferencias compara saldos, elige dos cuentas distintas e indica importe y fecha. Comprueba la salida y la entrada en Cuentas. Una transferencia se registra una sola vez.
5. Si falla una validación, corrige el campo antes de volver a guardar. Si se confirmó el guardado pero falló la consulta, pulsa Actualizar listado y verifica el historial antes de repetir. Cierra el módulo para volver a Inicio.

## Corregir un error

1. Usa Buscar para localizar el ID o parte del nombre o la descripción. Selecciona estado y filtros y pulsa **Actualizar listado**. **Limpiar filtros** recupera el conjunto completo. Actualizar abandona la edición en curso.
2. Selecciona la fila y pulsa **Ver detalles** o **Ver historial**. En el historial los importes monetarios se presentan en soles. Las horas de revisión están en UTC.
3. Para corregir, pulsa **Editar**. Cambia los campos necesarios, escribe el motivo en el editor y revisa la operación anterior y la propuesta antes de confirmar. **Nuevo** cancela la edición. Si el registro cambió en otra ventana, actualiza y vuelve a examinarlo.
4. Para anular, selecciona directamente la fila vigente, introduce el motivo y pulsa **Anular**. La acción es definitiva. Si hubo un error, revisa el historial antes de registrar una nueva operación. Los pagos vinculados deben corregirse desde **Suscripciones → Pagos**.
5. Para recuperar un catálogo selecciona **Inactivos** y pulsa **Reactivar**. **Eliminar** es permanente y requiere ausencia de referencias, incluso antiguas. El tipo de categoría permanece fijo. Para corregir una clasificación crea una categoría del tipo correcto.
6. Si se rechaza el cambio por saldo histórico, comprueba las operaciones posteriores de las cuentas afectadas. Un ingreso posterior no corrige un descubierto previo. No fuerces el cambio mediante SQL.

El inicio normal puede migrar bases compatibles. Prueba con un perfil aislado y datos sintéticos. Conserva los respaldos en un lugar protegido.


## Inicio y lectura de resultados

- **Saldo total** incluye los fondos de cuentas activas e inactivas. Solo los de las activas están disponibles. Para volver a operar con una cuenta inactiva, reactívala desde Cuentas.
- **Ingresos, gastos y balance** corresponden al mes en curso. **Posición neta** descuenta del saldo total la deuda que queda por pagar.
- Abre las pestañas de actividad, presupuestos, servicios y vencimientos para ver el detalle. Las otras cuatro muestran ingresos y gastos en seis meses, balance mensual, distribución del gasto del mes y uso de los límites. El porcentaje escrito puede superar el 100 % aunque la barra ya esté llena.
- Al salir de un módulo se vuelven a leer los datos. Pulsa **Inicio** para actualizar manualmente. «Sin registros» indica que no hay operaciones para la selección. Si aparece un error, vuelve a consultar antes de tomar decisiones.

## Manejo de los formularios del día 4

Busca por texto o por identificador con el prefijo `#`, por ejemplo `#12`. Usa **Buscar**, **Limpiar filtros** o **Actualizar**. Selecciona una fila para consultar **Ver detalles** o **Historial**. Los cambios sensibles solicitan un motivo y confirmación. **Volver** o Esc permite salir del editor sin guardar.

Introduce fechas como `2026-02-28` e importes en soles como `125.50` o `125,50`, con hasta dos decimales y sin separadores de miles. Selecciona cuentas, métodos y categorías activos. Si el registro cambió mientras lo editabas, actualiza, comprueba el historial y vuelve a introducir solo el cambio necesario. Si se guardó un cambio y falló la recarga, usa **Actualizar** antes de repetirlo. Al cambiar una búsqueda o un filtro desaparece el resultado anterior. Pulsa **Buscar** en los listados o **Actualizar** en Reportes.

### Presupuestos

1. En **Presupuestos → Nuevo** selecciona una categoría de gasto, indica el mes como `2026-02` y escribe el límite. Guarda y confirma. Solo cabe un presupuesto por categoría y mes.
2. En **Año o AAAA-MM** deja el campo vacío para ver todos los períodos, escribe `2026` para ver todo ese año o `2026-01` para consultar enero. Escribe siempre dos cifras para el mes, de `01` a `12`, sin espacios. Las entradas `2026-1`, `2026-00` y `2026-13` son inválidas.
3. Combina el período con una categoría y, si lo necesitas, un nombre o un identificador como `#12`. Al cambiar el filtro se retira la lista anterior. Pulsa **Buscar** o Intro. Si el período es inválido, el aviso explica el formato y la lista permanece vacía. Corrige el dato y repite la búsqueda.
4. **Actualizar** vuelve a leer los datos y aplica los filtros vigentes. Vaciar solo el período conserva los demás criterios. **Limpiar filtros** restablece todos. **Editar** permite cambiar el período y el límite. **Eliminar** retira el presupuesto y conserva los movimientos.
5. Observa el consumo real. Al llegar al 80 % aparece Advertencia, al 100 % Agotado y por encima Excedido. El exceso se muestra también en Inicio para el mes en curso. Un límite superado no impide un gasto que tenga fondos.

### Suscripciones

1. En **Nuevo** escribe el nombre, elige categoría de gasto y frecuencia mensual, trimestral o anual, e indica el próximo vencimiento. El precio es opcional.
2. Selecciona el servicio y pulsa **Registrar pago**. Comprueba período, importe real, cuenta, método y fecha. Confirma una vez. El sistema registra el gasto y actualiza el calendario. No registres otro gasto desde Movimientos.
3. En **Pagos** selecciona la fila y usa **Rectificar** para corregir importe, fecha, cuenta o método. Para liberar un período usa **Anular** sobre el último pago con vencimiento acreditado. Si hay pagos posteriores, revísalos antes. Los pagos antiguos sin fechas acreditadas no permiten reconstruirlas por suposición.
4. **Pausar** detiene nuevos pagos. **Reactivar** habilita el servicio pausado. **Cancelar servicio** es definitivo. **Eliminar** requiere haber retirado primero todos los pagos operativos. Cambiar el precio de referencia no cambia lo ya pagado. No hay cobros automáticos.
5. Si Inicio indica **Confirmar fecha** en un servicio heredado, comprueba si falta el vencimiento o si la fecha guardada corresponde a un período ya pagado. Desde **Editar** indica el próximo vencimiento que puedas acreditar en un mes posterior al último período vigente. Justifica y confirma el cambio. Si desconoces la fecha, deja el servicio pendiente. Por ejemplo, si ya se pagó enero y el próximo vencimiento confirmado es el 20 de febrero, escribe la fecha de febrero. Una vez corregida, la fecha queda protegida mientras haya pagos vigentes. Esta operación conserva los datos históricos.
6. Si aparece «El registro cambió de versión», cierra el editor y pulsa **Actualizar**. Comprueba el precio y el historial. Si el período ya figura pagado, evita volver a cobrarlo. Si sigue pendiente, confirma el importe real en un editor nuevo.

### Préstamos recibidos

1. En **Nuevo** indica entidad, cuenta receptora, capital, interés total, otros costos, fecha de desembolso, cuotas y vencimiento opcional. El desembolso aumenta el saldo y la deuda. Evita introducir un ingreso adicional.
2. **Registrar pago** requiere cuenta, método, fecha y desglose del capital, interés y otros costos efectivamente pagados. Deja en cero los componentes que no correspondan. Al menos uno debe ser positivo y ninguno puede superar su pendiente.
3. Consulta el desglose desplazando la tabla o con **Ver detalles**. Al llegar la deuda a cero, el estado cambia a Liquidado. Las cuotas son informativas. El programa no calcula una tasa ni reparte el contrato en cuotas individuales.
4. **Pagos** permite rectificar, anular o eliminar conservando evidencia. Con historial de pagos se bloquean los campos financieros del contrato. Para anular el desembolso se requiere ausencia de pagos vigentes y fondos suficientes en cada punto de la historia.
5. Cuando se indique que los pagos cambiaron, vuelve al listado y actualiza la deuda. Revisa el último abono y el saldo. Si todavía corresponde otro pago, abre un editor nuevo y confirma los componentes por separado.

### Reportes

1. Elige una de las diez consultas. Activa las casillas de fecha para acotar el intervalo. El botón **Mes de inicio** toma el mes y año del primer selector y completa ambas fechas.
2. Usa los filtros habilitados de cuenta, categoría, tipo y estado. Pulsa **Actualizar**. Para volver al alcance inicial del reporte pulsa **Limpiar filtros**.
3. Los totales monetarios excluyen anulaciones incluso al mostrarlas. Presupuestos considera meses completos, Suscripciones filtra por el próximo vencimiento y Préstamos por fecha del desembolso, con deuda **actual**. Los dos informes de pagos usan la fecha de pago.
4. Para conciliar con Inicio, elige Ingresos y gastos, marca el mismo mes y deja todas las cuentas y categorías. Una transferencia cambia la distribución de fondos. En los resultados de préstamos solo figuran intereses y costos ya pagados. «Costos financieros» identifica importes sin categoría propia.

## Cambios del día 5

### Confirmar, cancelar y eliminar

- **Registrar** propone un alta. **Editar** carga la fila y cambia el botón principal a **Guardar cambios**. **Cancelar** abandona el editor en Finanzas. En planificación usa **Volver** o Escape. Responder **No** en una confirmación conserva los datos originales.
- Si falta saldo, revisa el importe disponible, el solicitado y la fecha de la operación. Una corrección puede dejar un descubierto en otra fecha aunque hoy exista saldo. La aplicación vuelve a validar al confirmar.
- **Anular** conserva la fila e invalida su efecto. **Eliminar** retira la fila operativa de forma permanente y conserva la auditoría. Introduce el motivo, comprueba la cuenta y el importe y confirma solo una vez. Al eliminar un gasto activo de S/ 100 con saldo restante de S/ 400 deben quedar S/ 500. Si el gasto ya estaba anulado, eliminarlo no vuelve a sumar S/ 100.
- Eliminar un ingreso o un préstamo resta los fondos recibidos. Eliminar una transferencia revierte ambas cuentas. Si el destino ya gastó el dinero, revisa primero las operaciones dependientes. No registres un ingreso artificial para forzar la eliminación.
- En **Suscripciones → Pagos** elimina primero el último pago vigente cuyo calendario esté documentado. Se retiran el enlace, el registro del pago y el gasto. Se recupera el vencimiento previo. Los pagos antiguos sin fechas acreditadas requieren revisión. Para conservar el historial operativo puedes cancelar el servicio.
- En **Préstamos → Pagos** una eliminación vigente devuelve el dinero y repone la deuda por componente. Resuelve todos los pagos, incluidos los anulados, antes de eliminar el contrato. Si la lista cambió, pulsa **Actualizar** y elige de nuevo la fila.
- Los catálogos con referencias protegidas pueden mantenerse inactivos. Solo se retiran cuentas sin saldo ni dependencias. Los presupuestos conservan una revisión de su retirada.
- Cierra el módulo para actualizar Inicio. Abre Reportes o usa **Actualizar** con los mismos filtros. Si la pantalla no pudo recargarse, comprueba la operación antes de repetirla.

### Configuración

La pantalla identifica al titular, el inicio de sesión y las versiones de la aplicación y del esquema. Para cambiar la contraseña escribe la vigente, la nueva y su confirmación. La nueva debe ser diferente y tener de 15 a 128 unidades UTF-16. La casilla de visualización afecta a los cuatro campos. Oculta las claves antes de compartir pantalla. Tras el cambio vuelve a iniciar sesión.

Para **Crear respaldo** o **Restaurar respaldo** sigue el [procedimiento de seguridad y recuperación](15-ManualDeInstalacion.md). No hay recuperación de la contraseña olvidada. El archivo conserva información financiera en claro.

### Aceptación aislada y emergencia

Para ensayar, elige **Probar-FINANCE.cmd** en la carpeta de la arquitectura. Comprueba el título PRUEBAS y usa únicamente datos inventados. El perfil se conserva entre ejecuciones. Cierra una arquitectura antes de abrir la otra. Las copias de ensayo deben permanecer en `%LOCALAPPDATA%\FINANCE-Pruebas-V5\Backups`.

Crea una copia manual después de registrar la cuenta y después de cada cambio de contraseña. Solo la última copia acreditada sirve para la emergencia local. Si se detecta daño físico antes del acceso, acepta recuperar únicamente si puedes identificar esa copia. Indica el usuario y la contraseña. Después vuelve a iniciar sesión. Consulta los [límites y pasos de recuperación](15-ManualDeInstalacion.md) antes de intervenir.
