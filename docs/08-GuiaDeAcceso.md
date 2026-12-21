# FINANCE · Manual de usuario

[Volver al proyecto](../README.md) · [Instalación en Windows](15-ManualDeInstalacion.md) · [Solución de problemas](#solución-de-problemas)

FINANCE te ayuda a responder tres preguntas distintas. **¿Cuánto tengo?** Mira el saldo. **¿Cuánto me quedó este mes?** Mira el balance. **¿Cuánto tendría si pagara toda mi deuda?** Mira la posición neta.

Si es tu primera vez, sigue el [ejemplo de dos cuentas](#un-mes-en-dos-cuentas). Si solo necesitas corregir una operación, ve directamente a [Editar, anular, eliminar o desactivar](#corregir-una-operación).

## Índice

| Quiero… | Ir a |
|---|---|
| Entrar y entender la pantalla principal | [Registro e inicio de sesión](#registro-e-inicio-de-sesión) · [Inicio](#inicio) |
| Organizar mi dinero | [Cuentas](#cuentas) · [Categorías y métodos de pago](#categorías-y-métodos-de-pago) |
| Anotar una operación | [Movimientos](#movimientos) · [Transferencias](#transferencias) |
| Planificar gastos y pagos | [Presupuestos](#presupuestos) · [Suscripciones](#suscripciones) · [Préstamos](#préstamos) |
| Revisar o corregir cifras | [Reportes](#reportes) · [Corregir una operación](#corregir-una-operación) |
| Proteger mi información | [Configuración](#configuración) · [Respaldos](#respaldos) · [Recuperación de emergencia](#recuperación-de-emergencia) |
| Resolver una duda | [Preguntas frecuentes](#preguntas-frecuentes) · [Solución de problemas](#solución-de-problemas) · [Recomendaciones](#recomendaciones) |

## Registro e inicio de sesión

> [!IMPORTANT]
> Para practicar, abre **Probar-FINANCE.cmd** si recibiste la carpeta privada de ensayo. Comprueba que el título diga **PRUEBAS**. Si solo tienes el código o el ejecutable, sigue las [instrucciones de inicio aislado](15-ManualDeInstalacion.md#modo-de-pruebas). Usa únicamente datos ficticios. El programa sin argumentos abre el perfil normal.

1. Si el perfil es nuevo, aparecerá **Crea tu cuenta**. Escribe un nombre de usuario de 3 a 50 caracteres.
2. Elige una contraseña de 15 a 128 caracteres y repítela exactamente, incluidos los espacios. Pulsa **Crear cuenta**.
3. Cuando aparezca **Inicia sesión**, escribe el usuario y la contraseña. Pulsa **Iniciar sesión**. Si ya hay un titular, llegarás directamente a esta pantalla al abrir el programa.
4. Para salir sin cerrar FINANCE, pulsa **Cerrar sesión** en el menú lateral y confirma. Para terminar, cierra la ventana principal.

<img src="images/acceso.png" width="440" alt="Pantalla de acceso con el nombre de usuario y la contraseña vacíos">

Cada perfil admite **un usuario**. Las cuentas que creas después son lugares donde guardas dinero. Puedes tener varias con el mismo usuario.

## Inicio

El menú de la izquierda abre cada módulo. Cierra la ventana del módulo para volver a Inicio. Cuando guardas una operación se actualizan los indicadores. Pulsa **Inicio** para volver a consultar los datos.

![Inicio del perfil de demostración con los indicadores y la actividad reciente](images/inicio.png)

| Indicador | Qué significa | En el ejemplo |
|---|---|---:|
| Saldo total | Dinero que hay en todas tus cuentas, incluido el capital recibido de préstamos | S/ 1,090 |
| Activas / Inactivas | Fondos separados según puedas o no operar con esas cuentas | S/ 1,090 / S/ 0 |
| Ingresos | Dinero ganado o recibido como ingreso durante el mes que indica Inicio | S/ 1,000 |
| Gastos | Consumo del mes, incluidos los intereses y otros costos pagados | S/ 310 |
| Balance | Ingresos menos gastos del mes | S/ 690 |
| Deuda | Capital, intereses y otros costos todavía pendientes | S/ 440 |
| Posición neta | Saldo total menos la deuda pendiente | S/ 650 |

**Actividad reciente** muestra hasta 20 operaciones vigentes. En **Presupuestos**, **Servicios** y **Vencimientos** puedes revisar compromisos. Las demás pestañas comparan ingresos, gastos y balance de seis meses, desglosan los gastos del mes y muestran cuánto has consumido de tus límites.

## Un mes en dos cuentas

Las capturas muestran el área de trabajo de los formularios de FINANCE en modo **PRUEBAS**, con el usuario ficticio **Demo FINANCE** y operaciones de diciembre de 2026. Se omiten los marcos de las ventanas. La imagen de Configuración se centra en los controles de acceso y respaldo.

La instalación nueva empieza sin estos movimientos. Para repetir el ejercicio, elige fechas del mes actual que ya hayan llegado. Si haces varias operaciones el mismo día, sigue el orden de la tabla.

Crea dos cuentas llamadas **Banco** y **Efectivo** con saldo inicial cero. Registra cada operación una sola vez. Cada fila muestra los soles que deben quedar después de ese paso.

| Paso | Operación | Banco | Efectivo | Total |
|---|---|---:|---:|---:|
| 1 | [Crear las dos cuentas](#cuentas) | 0 | 0 | 0 |
| 2 | [Ingresar 1,000 por un proyecto de diseño](#movimientos) | 1,000 | 0 | 1,000 |
| 3 | Pagar 200 de alimentación desde Banco | 800 | 0 | 800 |
| 4 | [Retirar 300 del banco para llevarlos en efectivo](#transferencias) | 500 | 300 | 800 |
| 5 | Pagar 60 de transporte en efectivo | 500 | 240 | 740 |
| 6 | [Pagar 40 por Aula virtual desde Banco](#suscripciones) | 460 | 240 | 700 |
| 7 | [Recibir un préstamo de 500 en Banco](#préstamos) | 960 | 240 | 1,200 |
| 8 | Pagar desde Banco 100 de capital, 8 de interés y 2 de otros costos | 850 | 240 | 1,090 |

**Cómo introducir los importes.** Para mil soles escribe `1000`. Para doce soles y cincuenta céntimos puedes escribir `12.50` o `12,50`. Omite el símbolo de moneda y los separadores de miles. El programa puede mostrar `S/ 1,000.00` después de guardar.

## Cuentas

1. Abre **Cuentas**. Si estabas editando una fila, pulsa **Nuevo**.
2. Escribe el nombre y elige **BANCARIA**, **EFECTIVO** o **BILLETERA**. En el ejercicio, Banco es bancaria y Efectivo es de tipo efectivo.
3. En **Saldo inicial** indica cuánto había al empezar a llevar el registro. Usa `0` para el ejercicio. Selecciona una fecha de **Apertura** anterior o igual a la primera operación.
4. Pulsa **Registrar**, revisa y confirma. Repite los pasos para la segunda cuenta.
5. Consulta la columna **Saldo**. La columna **Inicial** conserva el importe de apertura. Evita registrar ese importe otra vez como ingreso.

![Cuentas Banco y Efectivo con saldos finales de 850 y 240 soles](images/cuentas.png)

El aviso inferior explica por qué no puedes eliminar la cuenta seleccionada. Una cuenta con dinero necesita quedar a cero antes de desactivarla o eliminarla. Si ya tiene historial, la apertura y el saldo inicial quedan protegidos.

## Categorías y métodos de pago

Para una compra de alimentos, **Banco** indica de dónde salió el dinero, **Alimentación** explica en qué lo gastaste y **Tarjeta de débito** identifica cómo pagaste.

1. Abre **Categorías** y comprueba si ya existe la que necesitas. Para añadir otra, escribe el nombre, selecciona **INGRESO** o **GASTO** y pulsa **Registrar**. Puedes añadir una descripción.
2. Abre **Métodos de pago**. Revisa los existentes o escribe el nombre del nuevo método y pulsa **Registrar**.
3. Para cambiar un nombre, selecciona la fila, pulsa **Editar** y después **Guardar cambios**. Para cambiar el tipo de una categoría, crea otra del tipo correcto. El tipo de la original permanece fijo.

Una categoría o método inactivo puede seguir figurando en el historial. Para volver a utilizarlo, elige **Inactivos**, pulsa **Actualizar listado**, selecciona la fila y usa **Reactivar**.

## Movimientos

1. Abre **Movimientos** y pulsa **Nuevo** si aparece **Guardar cambios**.
2. Elige **INGRESO** o **GASTO**. Selecciona la cuenta, una categoría del mismo tipo y el método de pago.
3. Escribe un importe positivo, la fecha y una descripción. Para el paso 2 del ejemplo usa **Banco**, **Trabajos independientes**, **Transferencia bancaria**, `1000` y «Proyecto de diseño».
4. Pulsa **Registrar**. Comprueba los datos de la confirmación y acepta una sola vez.
5. Registra el gasto de alimentación por `200` en **Banco**. [Transfiere S/ 300 a Efectivo](#transferencias) antes de registrar allí el gasto de transporte por `60`. Comprueba los saldos del [ejercicio](#un-mes-en-dos-cuentas).

![Gasto de alimentación de 200 soles seleccionado en modo de edición](images/movimientos.png)

La imagen muestra **Editar** sobre una operación existente. El número de **Guardar cambios #2** identifica esa fila. Si solo querías verla, usa **Cancelar**.

**Para encontrar un registro**, escribe el número de la fila o parte de la descripción en **Buscar**. Puedes filtrar por estado, tipo, cuenta o categoría. Marca **Desde** y **Hasta** para aplicar las fechas, incluidos los extremos. Pulsa **Actualizar listado**. Esta acción abandona la edición. **Limpiar filtros** recupera el conjunto completo.

## Transferencias

Usa esta opción cuando el dinero siga siendo tuyo al cambiar de lugar. Un retiro del banco para llevar efectivo es una transferencia entre tus propias cuentas.

1. En **Transferencias**, selecciona **Banco** como origen y **Efectivo** como destino. Deben ser cuentas distintas y activas.
2. Escribe `300`, selecciona la fecha e indica, si quieres, «Retiro para gastos diarios».
3. Pulsa **Registrar** y confirma. Comprueba ambas cuentas.

![Transferencia ya registrada de Banco a Efectivo por 300 soles, abierta para revisión en el editor](images/transferencias.png)

**Una transferencia propia no aumenta ni disminuye el saldo total.** En el paso 4, Banco baja de S/ 800 a S/ 500 y Efectivo sube a S/ 300. El total sigue en S/ 800. La captura se tomó al terminar el mes de ejemplo, por eso los selectores muestran los saldos finales. Evita añadir un gasto y un ingreso por el mismo traslado.

## Presupuestos

1. Abre **Presupuestos** y pulsa **Nuevo**. Selecciona una categoría de gasto, el período y el límite. Para el ejemplo usa **Alimentación**, `2026-12` y `400`. Si estás practicando en otro mes, cambia el período.
2. Pulsa **Guardar** y confirma. Solo puede haber un presupuesto por categoría y mes.
3. Revisa **Consumido**, **Disponible** y **Consumo %**. Un gasto de S/ 200 consume la mitad de un límite de S/ 400. El presupuesto se calcula con los gastos registrados.
4. Para buscar, deja el período vacío, escribe el año completo (`2026`) o el mes exacto (`2026-01`). Puedes combinarlo con la categoría y el nombre o un identificador como `#12`. Pulsa **Buscar**.

![Presupuestos de alimentación, suscripciones y transporte con sus porcentajes de consumo](images/presupuestos.png)

El estado cambia a **Advertencia** desde el 80 %, **Agotado** al llegar al 100 % y **Excedido** al superarlo. El límite te avisa y permite gastar si hay fondos. El porcentaje escrito puede superar el 100 % aunque la barra esté llena.

**Editar** permite ajustar período y límite. **Eliminar** retira el presupuesto y conserva los gastos. **Actualizar** vuelve a leer los datos con los filtros vigentes.

## Suscripciones

1. En **Suscripciones → Nuevo** escribe el nombre del servicio, elige una categoría de gasto y la frecuencia mensual, trimestral o anual. Indica el próximo vencimiento y, si lo conoces, el precio de referencia. Pulsa **Guardar** y confirma.
2. Para el ejemplo crea **Aula virtual** con categoría **Suscripciones**, frecuencia mensual y precio `40`. Usa un vencimiento del mes de práctica.
3. Cuando hayas pagado, selecciona el servicio y pulsa **Registrar pago**. Revisa el período indicado, la cuenta, el método, la fecha y el importe real. Guarda y confirma.
4. Comprueba **Pagos** y el próximo **Vencimiento**. FINANCE registra el gasto vinculado y adelanta el calendario. Evita duplicarlo en Movimientos.

![Aula virtual con un pago registrado y el siguiente vencimiento en enero](images/suscripciones.png)

- **Pausar** suspende el registro de nuevos pagos. **Reactivar** permite continuar. **Cancelar servicio** es definitivo dentro de FINANCE. Para cancelar el servicio real debes contactar con el proveedor.
- **Editar** permite cambiar el precio de referencia sin alterar importes ya pagados. El programa no realiza cobros automáticos.
- En **Pagos**, usa **Rectificar** para corregir un importe, fecha, cuenta o método. Para liberar un período, revisa primero los pagos posteriores. Solo se puede revertir el último vencimiento vigente documentado.
- Al eliminar un pago vigente se retiran también el gasto vinculado y su efecto en la cuenta, y se recupera el vencimiento anterior. Para eliminar el servicio, primero deben resolverse sus pagos.

## Préstamos

### Registrar dinero recibido

1. En **Préstamos → Nuevo** indica quién te prestó el dinero y en qué cuenta lo recibiste.
2. Anota por separado el **Capital**, el **Interés total** y **Otros costos**. Para el ejemplo usa `500`, `40` y `10`. Elige **Banco**, la fecha del desembolso y cinco cuotas. El vencimiento es opcional.
3. Guarda y confirma. Entran S/ 500 en la cuenta y nace una deuda de S/ 550. **El capital recibido es dinero que debes devolver.** Registrarlo también como ingreso duplicaría el dinero disponible y aumentaría indebidamente el balance mensual.

### Registrar un abono

1. Selecciona el préstamo y pulsa **Registrar pago**. Elige cuenta, método y fecha.
2. Escribe `100` en **Capital pagado**, `8` en **Interés pagado** y `2` en **Otros costos**. Deja en cero los componentes que no correspondan. Al menos uno debe ser positivo y ninguno puede superar su propio pendiente.
3. Guarda y confirma. De la cuenta salen S/ 110. Solo S/ 10 cuentan como gasto financiero. La deuda pasa de S/ 550 a **S/ 440**.
4. Desplaza la tabla hacia la derecha o pulsa **Ver detalles**. Quedan S/ 400 de capital, S/ 32 de interés y S/ 8 de costos.

![Préstamo ficticio de 500 soles con deuda pendiente de 440 tras el primer abono](images/prestamos.png)

**Pagos** permite rectificar, anular o eliminar abonos. Retirar un abono vigente devuelve el dinero a la cuenta y repone la deuda por componente. Con historial de pagos, los campos financieros del contrato quedan protegidos. Para eliminar el contrato deben resolverse incluso los pagos anulados.

Al llegar la deuda a cero, el préstamo aparece **Liquidado**. El número de cuotas es informativo. FINANCE no calcula tasas ni divide el contrato en cuotas individuales.

## Reportes

1. Abre **Reportes** y elige **Ingresos y gastos** para comprobar el balance de Inicio.
2. Selecciona el mes en **Desde** y pulsa **Mes de inicio** para completar el intervalo. También puedes marcar las dos fechas y elegir otro período.
3. Para comparar con Inicio, deja todas las cuentas, categorías y tipos, con estado **Vigentes**. Pulsa **Actualizar** y lee los totales al pie.
4. Si cambias un filtro, el resultado anterior desaparece. Pulsa **Actualizar** para consultar otra vez o **Limpiar filtros** para volver a la selección inicial.

![Reporte mensual con ingresos de 1,000 soles, gastos de 310 y balance de 690](images/reportes.png)

**Comprobación del ejemplo.** Alimentación (S/ 200), transporte (S/ 60), suscripción (S/ 40) e intereses y costos pagados (S/ 10) suman S/ 310. Al restarlos de los S/ 1,000 ganados quedan S/ 690. El capital recibido y el devuelto explican los S/ 400 adicionales que aparecen en el saldo total.

| Consulta | Cómo interpretarla |
|---|---|
| Ingresos y gastos · Movimientos por cuenta | La tabla puede mostrar transferencias. El balance excluye transferencias y anulaciones. |
| Gastos por categoría · Ingresos por categoría | Compara los importes de cada grupo. Los intereses y costos pagados aparecen como costos financieros. |
| Transferencias | Muestra cuánto dinero moviste entre cuentas propias. |
| Presupuestos | Considera meses completos. |
| Suscripciones · Pagos de servicios | La primera filtra por próximo vencimiento y la segunda por fecha de pago. |
| Préstamos y deuda · Pagos de préstamos | La primera filtra por desembolso y muestra la deuda actual. La segunda usa la fecha de cada abono. |

## Corregir una operación

| Acción | Cuándo elegirla | Qué ocurre |
|---|---|---|
| **Editar** o **Rectificar** | La operación ocurrió, pero algún dato es incorrecto. | Se sustituye el efecto anterior por el corregido. |
| **Anular** | Quieres dejar constancia de una operación que ya no debe contar. | La fila permanece como anulada y deja de afectar los totales. |
| **Eliminar** | Debes retirar una fila del listado y sus dependencias lo permiten. | La retirada es permanente. Las bajas financieras conservan evidencia. |
| **Desactivar** | Ya no usas una cuenta, categoría o método. | Se conserva el historial y puedes reactivar la referencia. |

1. Selecciona la fila. Usa **Ver detalles** y, según el módulo, **Ver historial** o **Historial** para reconocerla. Las horas de revisión se expresan en UTC.
2. Para corregir un movimiento o una transferencia, pulsa **Editar**, cambia los datos, escribe el motivo y pulsa **Guardar cambios**. Para anular o eliminar, selecciona la fila, escribe el motivo y pulsa la acción correspondiente.
3. Revisa el importe y el efecto que muestra la confirmación. **No** conserva los datos originales. Para salir sin guardar usa **Cancelar** en el formulario o **Volver** en el editor de planificación.
4. Comprueba el saldo. Si eliminas un gasto vigente de S/ 100 cuando quedaban S/ 400, el saldo vuelve a S/ 500. Eliminar un gasto ya anulado no devuelve otros S/ 100.

**Por qué se puede bloquear un cambio.** Si retiras un ingreso que ya habías usado, la cuenta podría quedar por debajo de cero en una fecha intermedia. Lo mismo ocurre si eliminas una transferencia y el destino ya gastó los fondos. Revisa las operaciones dependientes en orden de fecha. Evita inventar un ingreso para forzar el cambio.

## Configuración

### Cambiar la contraseña

1. Abre **Configuración** y escribe la contraseña actual.
2. Introduce una nueva contraseña diferente, de 15 a 128 caracteres, y confírmala. **Mostrar contraseñas** afecta a los cuatro campos. Evita usarlo si compartes la pantalla.
3. Pulsa **Cambiar contraseña** y confirma. La sesión se cerrará.
4. Vuelve a entrar y **crea un respaldo nuevo**. El cambio de clave invalida la acreditación anterior para emergencias.

![Zona de contraseña y respaldos de Configuración, con todos los campos vacíos](images/configuracion.png)

## Respaldos

> [!WARNING]
> La base y las copias guardan información sin cifrar. Quien tenga acceso a los archivos podría leerla. Conserva las copias en una ubicación privada y no las adjuntes a consultas de soporte.

### Crear una copia

1. En **Configuración**, escribe la contraseña actual y pulsa **Crear respaldo**.
2. Elige un nombre nuevo con extensión `.db` en un disco local fijo. En PRUEBAS usa la carpeta propuesta de [copias de ensayo](15-ManualDeInstalacion.md#ubicación-de-los-datos). Evita sobrescribir o renombrar la base en uso.
3. Espera el aviso de que el respaldo está habilitado para recuperación. Si el aviso dice que la copia quedó sin acreditar, repite con otro nombre. Guarda por separado la contraseña que tenía el perfil cuando creaste la copia.

### Restaurar una copia con la sesión abierta

**La restauración reemplaza todos los datos actuales.** Los cambios posteriores a la copia dejarán de aparecer. Antes de confirmar, crea una copia independiente del estado actual y comprueba que elegiste el archivo correcto.

1. Escribe la contraseña actual. Si la copia tenía otra, introdúcela en **Clave de la copia si era distinta**.
2. Pulsa **Restaurar respaldo**. Elige una copia propia del mismo titular. Revisa el nombre y confirma.
3. La aplicación conserva una copia preventiva y, si termina correctamente, cierra la sesión. Entra con tu contraseña vigente y comprueba saldos, deudas y vencimientos.

### Recuperación de emergencia

Si el programa detecta determinados daños antes del acceso, puede ofrecer recuperar **la última copia manual acreditada**. Necesitas el mismo perfil de Windows, su comprobante local, el archivo exacto y las credenciales. Si aceptas, elige la copia, introduce usuario y contraseña y vuelve a iniciar sesión cuando termine.

Si la opción no aparece o la recuperación falla, conserva los archivos y solicita ayuda. No borres la base ni sus archivos auxiliares. Consulta los [requisitos y límites de recuperación](15-ManualDeInstalacion.md#recuperación-de-emergencia).

## Preguntas frecuentes

**¿Puedo crear otro usuario?** Cada base admite un titular. Para separar el dinero en efectivo del dinero en el banco, crea dos cuentas financieras.

**¿Qué hago si olvidé la contraseña?** FINANCE no permite recuperarla ni restablecerla desde la pantalla de acceso. La recuperación de emergencia también exige credenciales.

**¿Por qué un pago aparece en Movimientos y no puedo editarlo allí?** Si está vinculado a un servicio, abre **Suscripciones → Pagos**. Así el gasto, el calendario y el pago permanecen relacionados.

**¿Qué significa «Confirmar fecha» en un servicio antiguo?** Falta un vencimiento fiable. Revisa el último período vigente y usa **Editar** para indicar una fecha comprobada de un mes posterior. Si desconoces la fecha, deja el servicio pendiente.

## Solución de problemas

| Síntoma | Qué hacer |
|---|---|
| El acceso falla | Revisa nombre y contraseña. Espera unos segundos antes de volver a intentarlo. |
| El perfil ya está abierto | Cierra la otra instancia, incluida la de otra arquitectura. No borres archivos de bloqueo. |
| El importe se rechaza | Escribe un número positivo sin miles y con un máximo de dos decimales. En un saldo inicial se admite cero. |
| No aparece una categoría | Comprueba que esté activa y coincida con el tipo de movimiento. |
| El filtro de presupuesto está vacío | Corrige el período y pulsa **Buscar**. Usa `2026-01`, no `2026-1`. |
| No se permite eliminar una cuenta | Comprueba su saldo y su historial. Si ya tiene referencias protegidas, déjala a cero y desactívala. |
| Se guardó, pero la lista no se actualizó | Revisa **Actualizar listado** o **Actualizar** antes de repetir la operación. |
| El registro cambió mientras lo editabas | Actualiza la consulta, comprueba los últimos cambios y vuelve a abrir la fila. |
| Inicio y Reportes no coinciden | Pulsa **Inicio** y compara el mismo mes, cuentas y categorías. Distingue saldo acumulado, balance mensual y deuda pendiente. |

## Recomendaciones

- Crea una copia después del registro, tras cambiar la contraseña y antes de realizar correcciones importantes.
- Al terminar el mes, compara el saldo de cada cuenta con sus operaciones. Revisa por separado las transferencias y la deuda.
- Cierra la sesión al dejar el equipo. Si necesitas ayuda, describe el problema con datos ficticios y sin compartir claves, archivos ni rutas privadas.

[Volver al índice](#índice) · [Instalación y recuperación](15-ManualDeInstalacion.md) · [FINANCE](../README.md)
