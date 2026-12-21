# Requerimientos y aceptación

Estado del día 5. El alcance de las pruebas automatizadas y las comprobaciones manuales pendientes se detalla en [Pruebas](07-Pruebas.md).

| ID | Requerimiento | Prioridad | Criterio verificable | Estado |
|---|---|---|---|---|
| RF-001 | Acceso local individual | Alta | Crear un único usuario y verificar credenciales mediante PBKDF2 con salt aleatorio | Implementado en CORE, DATA y WinForms |
| RF-002 | Registrar cuentas y movimientos | Alta | Asociar importe positivo a titular, cuenta, categoría, método y fecha válida | Servicios y pantallas integrados |
| RF-003 | Transferir entre cuentas propias | Alta | Disminuir origen, aumentar destino e impedir el mismo origen/destino | Integrado y probado con SQLite |
| RF-009 | Administrar categorías y métodos | Alta | Registrar, editar, desactivar y conservar referencias históricas | Integrado |
| RF-010 | Consultar movimientos | Alta | Combinar cuenta, período, tipo y categoría | Implementado, filtros pendientes de verificación manual |
| RF-004 | Administrar presupuestos | Media | Un límite positivo por usuario, categoría de gasto y período | Implementado con estados y saldo |
| RF-005 | Registrar suscripciones | Media | Un pago por suscripción y período, ligado a un único movimiento | Integrado con pagos y auditoría |
| RF-006 | Gestionar préstamos | Alta | Separar capital, interés y costos e impedir pagos superiores a lo pactado | Integrado con pagos y auditoría |
| RF-007 | Consultar resultados | Media | Obtener saldo, flujo de ingresos/gastos, deuda y pagos | Inicio y Reportes integrados |
| RF-008 | Inicializar y migrar | Alta | Instalar 35 filas en V5 nueva y obtener el mismo catálogo al migrar una V1 admisible, V2, V3 o V4 compatible, conservando sus datos | Probado con bases sintéticas |
| RF-011 | Rectificar y anular | Alta | Conservar ID, versión, titular, motivo, UTC y valores antes/después. Excluir anulaciones de los importes | Implementado |
| RF-012 | Recuperar o retirar catálogos | Alta | Reactivar con el mismo ID. Rechazar bajas con fondos y borrados con dependencias | Implementado |
| RF-013 | Consultar historial | Alta | Mostrar detalles y cambios, incluso tras anular | Implementado |
| RF-014 | Planificar y alertar | Alta | Mostrar saldo y umbrales del 80 % y 100 % sin bloquear gastos válidos | Implementado |
| RF-015 | Corregir un pago recurrente | Alta | Revertir conjuntamente gasto, enlace, vencimiento y revisión si falla cualquier paso | Implementado para vencimientos conocidos |
| RF-016 | Liquidar o corregir deuda | Alta | Recalcular saldo y deuda por componente sin contabilizar capital como resultado | Implementado |
| RF-017 | Conciliar Inicio y reportes | Alta | Con iguales filtros, sumar solo efectos vigentes y mantener los saldos inactivos en el total | Implementado |
| RF-018 | Eliminar una operación | Alta | Confirmar con motivo, comprobar versión, conservar identidad y auditoría y recalcular saldos sin duplicar devoluciones | Implementado con límites de dependencias |
| RF-019 | Configurar credenciales | Alta | Exigir la clave vigente y dos entradas iguales de la nueva, comprobar persistencia y cerrar sesión | Probado en servicios |
| RF-020 | Respaldar y restaurar | Alta | Autenticar ambas bases, conservar la clave vigente, validar catálogo, recuperar el estado anterior al fallar | Simulacro sintético |
| RF-021 | Anticipar salidas | Alta | Evitar confirmación con saldo insuficiente y validar otra vez en el guardado | Probado en datos y en el editor de movimientos |
| RNF-008 | Actualizar una V3 existente | Alta | Obtener copia V3 verificable y revertir interrupciones e importes incompatibles antes de confirmar V4 | Verificado con datos sintéticos |
| RNF-007 | Concurrencia | Alta | Rechazar versiones antiguas del registro y del contrato, incluidos cambios en pagos parciales. Revertir ante fallo de auditoría o saldo histórico negativo | Implementado |
| RNF-001 | Plataforma de escritorio | Alta | Compilar los cuatro proyectos para .NET Framework 4.8 en Windows | Compilación con MSBuild de VS Community 2026. Diseñador y VS 2022 pendientes |
| RNF-002 | Integridad monetaria | Alta | Almacenar céntimos enteros, activar FK y agrupar operaciones relacionadas en transacciones | Conversión y servicios integrados con pruebas |
| RNF-003 | Confidencialidad | Alta | Consultas parametrizadas, credenciales derivadas y exclusiones de datos personales en Git | Repositorio parametrizado, PBKDF2 y exclusiones de Git activos |
| RNF-004 | Mantenibilidad | Alta | CORE independiente, proyectos compilables y pruebas paralelas aisladas | Verificado |
| RNF-005 | Localización | Media | Idioma español, moneda PEN y tema oscuro | Configuración sembrada y formularios de acceso en español con tema oscuro |
| RNF-006 | Recuperación | Media | Restaurar una copia consistente en un entorno separado | Simulación en V5 y restauración de una V4 en entorno temporal |

## Actores y casos de uso principales

El **titular local** es el único actor funcional. El **desarrollador o responsable de mantenimiento** prepara el esquema y verifica migraciones en entornos separados. SQLite es un componente interno.

| Caso | Actor y requisito | Precondición y recorrido previsto | Resultado y disponibilidad |
|---|---|---|---|
| CU-01 · Acceder | Titular · RF-001 | Con usuario registrado, introducir credenciales y verificar el derivado almacenado | Verificado mediante formularios y una base sintética |
| CU-02 · Registrar una operación | Titular · RF-002 | Elegir cuenta abierta, fecha, categoría y método; registrar el importe | El saldo incorpora el movimiento; registro desde Movimientos |
| CU-03 · Mover fondos | Titular · RF-003 | Seleccionar dos cuentas propias distintas, fecha e importe | Un traspaso modifica ambos saldos sin afectar el flujo de ingresos y gastos; probado en TESTS |
| CU-04 · Planificar y pagar | Titular · RF-004 a RF-006 | Asignar límite mensual; vincular un gasto a una suscripción o distribuir un pago de deuda | Alta y desistimiento antes de guardar un presupuesto automatizados. Recorrido manual completo pendiente |
| CU-05 · Consultar posición | Titular · RF-007 | Consultar saldos, flujos y obligaciones a partir de operaciones registradas | Conciliación visible y diez consultas con datos sintéticos. Revisión manual pendiente |
| CU-06 · Preparar o migrar | Mantenimiento · RF-008 | Identificar base nueva, V5 actual, V2, V3 o V4 compatible o V1 admisible, aplicar los scripts correspondientes y verificar integridad | Inicializador integrado en el arranque y probado con bases temporales |
| CU-07 · Corregir | Titular · RF-011 y RF-013 | Seleccionar una operación vigente, revisar datos, justificar y confirmar | Se guarda una revisión o se conserva íntegro el estado anterior |
| CU-08 · Recuperar catálogo | Titular · RF-012 | Filtrar inactivos, seleccionar y reactivar | El registro vuelve a estar disponible con su identidad anterior |

## Criterios de revisión del propietario

| Alcance | Evidencia técnica requerida | Aceptación pendiente |
|---|---|---|
| RF-004 · FIL-01 | Admitir solo año de cuatro cifras, año y mes válido de dos cifras o campo vacío. Retirar los resultados al editar y mostrar un aviso ante entradas inválidas. Combinar con categoría e identificador, recargar sin perder criterios y permitir limpiar todos los filtros | Comprobar manualmente la claridad del aviso, la navegación por teclado y el escalado |
| RF-004 y RN-018 | Cancelar un alta sin persistirla, guardar 42,15 y comprobar tanto el repositorio como la tabla. Rechazar fracciones de céntimo antes de convertir | Revisar textos, navegación y confirmaciones de los editores |
| RF-005 y RF-015 | Permitir al titular corregir un vencimiento ausente o ya cubierto, indicando un mes posterior al último pago vigente. Conservar sin fechas inventadas los pagos heredados | Decidir si se admite en el futuro algún procedimiento especial para anular pagos sin calendario demostrable |
| RF-006, RF-016 y RNF-007 | Dos ediciones del mismo estado financiero no pueden confirmar abonos parciales sin volver a leer la deuda. Un abono posterior deliberado sigue siendo válido | Revisar los mensajes de conflicto y la operativa en dos ventanas |
| RF-007 y RF-017 | Comparar valores de Inicio y Reportes con importes conocidos. Al modificar filtros se invalidan filas y totales previos hasta actualizar | Evaluar legibilidad, filtros combinados y plazos aceptables en el equipo de destino |
| RNF-006 y RNF-008 | Rechazar desbordamientos, conservar V3 ante fallo y poder reabrir la copia sintética | Repetir el ejercicio en el equipo de destino con datos sintéticos |

**Verificación parcial.** RF-010 y RF-017 conservan pendiente la combinación manual de filtros, RF-015 limita la anulación al último vencimiento acreditado y RNF-006 tiene [evidencia sintética](14-PruebasFinales.md) y requiere prueba manual de los selectores y permisos. Verificar la integridad de una copia o la reversión de una transacción cubre solo una parte de la recuperación. RNF-003 cubre autenticación y manejo de datos en la aplicación. La protección del archivo y de sus copias frente al acceso local requiere controles del sistema operativo. Véanse los [riesgos y pendientes](12-CierreDia4.md#comprobaciones-y-pendientes).

La evidencia técnica acredita únicamente los escenarios descritos. La decisión de aceptación, continuidad o publicación corresponde al propietario.
