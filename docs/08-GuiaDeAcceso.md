# Guía de registro, inicio y cierre de sesión

1. Abre GASTOS PERSONALES. Al primer inicio, la aplicación crea y verifica su base local. Si ya existe un titular, aparece el inicio de sesión.
2. Para crear la cuenta, introduce un nombre de 3 a 50 caracteres y una contraseña de 15 a 128 unidades UTF-16. Repite la contraseña exactamente, incluidos los espacios. Puedes usar Tab para avanzar y Enter para enviar.
3. Después de crear la cuenta, aparece la pantalla de acceso con la confirmación. Introduce el mismo nombre y contraseña. La casilla de visualización solo afecta a la pantalla actual.
4. Un acceso correcto muestra Inicio, la identidad del titular y la fecha local. Los indicadores con guion corresponden a etapas futuras. Los módulos disponibles se abren desde el menú lateral.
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
2. Selecciona la fila y pulsa **Ver detalles** o **Ver historial**. En el historial las cantidades con sufijo centimos se expresan en céntimos. Las horas de revisión están en UTC.
3. Para corregir, pulsa **Editar**. Cambia los campos necesarios, escribe el motivo en el editor y revisa la operación anterior y la propuesta antes de confirmar. **Nuevo** cancela la edición. Si el registro cambió en otra ventana, actualiza y vuelve a examinarlo.
4. Para anular, selecciona directamente la fila vigente, introduce el motivo y pulsa **Anular**. La acción es definitiva. Si hubo un error, revisa el historial antes de registrar una nueva operación. Los pagos vinculados deben corregirse junto a la suscripción en una etapa posterior.
5. Para recuperar un catálogo selecciona **Inactivos** y pulsa **Reactivar**. **Eliminar** es permanente y requiere ausencia de referencias, incluso antiguas. El tipo de categoría permanece fijo. Para corregir una clasificación crea una categoría del tipo correcto.
6. Si se rechaza el cambio por saldo histórico, comprueba las operaciones posteriores de las cuentas afectadas. Un ingreso posterior no corrige un descubierto previo. No fuerces el cambio mediante SQL.

El inicio normal puede migrar bases compatibles. Prueba con un perfil aislado y datos sintéticos. Conserva los respaldos en un lugar protegido.
