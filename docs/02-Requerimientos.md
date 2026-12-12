# Requerimientos y aceptación

Estado del día 3. «SQLite» significa que el almacenamiento o cálculo existe y todavía requiere integración con la aplicación.

| ID | Requerimiento | Prioridad | Criterio verificable | Estado |
|---|---|---|---|---|
| RF-001 | Acceso local individual | Alta | Crear un único usuario y verificar credenciales mediante PBKDF2 con salt aleatorio | Implementado en CORE, DATA y WinForms |
| RF-002 | Registrar cuentas y movimientos | Alta | Asociar importe positivo a titular, cuenta, categoría, método y fecha válida | Servicios y pantallas integrados |
| RF-003 | Transferir entre cuentas propias | Alta | Disminuir origen, aumentar destino e impedir el mismo origen/destino | Integrado y probado con SQLite |
| RF-009 | Administrar categorías y métodos | Alta | Registrar, editar, desactivar y conservar referencias históricas | Integrado |
| RF-010 | Consultar movimientos | Alta | Combinar cuenta, período, tipo y categoría | Implementado, filtros pendientes de verificación manual |
| RF-004 | Administrar presupuestos | Media | Un límite positivo por usuario, categoría de gasto y período | SQLite; integración pendiente |
| RF-005 | Registrar suscripciones | Media | Un pago por suscripción y período, ligado a un único movimiento | SQLite probado |
| RF-006 | Gestionar préstamos | Alta | Separar capital, interés y costos e impedir pagos superiores a lo pactado | SQLite probado |
| RF-007 | Consultar resultados | Media | Obtener saldo, flujo de ingresos/gastos, deuda y pagos | Cuatro vistas financieras y una de dependencias. Reportes pendientes |
| RF-008 | Inicializar y migrar | Alta | Instalar 35 filas en V3 nueva y obtener el mismo catálogo al migrar una V1 admisible o V2 compatible, conservando sus datos | Probado con bases sintéticas |
| RF-011 | Rectificar y anular | Alta | Conservar ID, versión, titular, motivo, UTC y valores antes/después. Excluir anulaciones de los importes | Implementado |
| RF-012 | Recuperar o retirar catálogos | Alta | Reactivar con el mismo ID. Rechazar bajas con fondos y borrados con dependencias | Implementado |
| RF-013 | Consultar historial | Alta | Mostrar detalles y cambios, incluso tras anular | Implementado |
| RNF-007 | Concurrencia | Alta | Rechazar versiones antiguas y revertir ante fallo de auditoría o saldo histórico negativo | Implementado |
| RNF-001 | Plataforma de escritorio | Alta | Compilar los cuatro proyectos para .NET Framework 4.8 en Windows | Verificado en VS Community 2026; VS 2022 pendiente |
| RNF-002 | Integridad monetaria | Alta | Almacenar céntimos enteros, activar FK y agrupar operaciones relacionadas en transacciones | Conversión y servicios integrados con pruebas |
| RNF-003 | Confidencialidad | Alta | Consultas parametrizadas, credenciales derivadas y exclusiones de datos personales en Git | Repositorio parametrizado, PBKDF2 y exclusiones de Git activos |
| RNF-004 | Mantenibilidad | Alta | CORE independiente, proyectos compilables y pruebas paralelas aisladas | Verificado |
| RNF-005 | Localización | Media | Idioma español, moneda PEN y tema oscuro | Configuración sembrada y formularios de acceso en español con tema oscuro |
| RNF-006 | Recuperación | Media | Restaurar una copia consistente en un entorno separado | Estrategia propuesta; ejecución pendiente |

## Actores y casos de uso principales

El **titular local** es el único actor funcional. El **desarrollador o responsable de mantenimiento** prepara el esquema y verifica migraciones en entornos separados. SQLite es un componente interno.

| Caso | Actor y requisito | Precondición y recorrido previsto | Resultado y disponibilidad |
|---|---|---|---|
| CU-01 · Acceder | Titular · RF-001 | Con usuario registrado, introducir credenciales y verificar el derivado almacenado | Verificado mediante formularios y una base sintética |
| CU-02 · Registrar una operación | Titular · RF-002 | Elegir cuenta abierta, fecha, categoría y método; registrar el importe | El saldo incorpora el movimiento; registro desde Movimientos |
| CU-03 · Mover fondos | Titular · RF-003 | Seleccionar dos cuentas propias distintas, fecha e importe | Un traspaso modifica ambos saldos sin afectar el flujo de ingresos y gastos; probado en TESTS |
| CU-04 · Planificar y pagar | Titular · RF-004 a RF-006 | Asignar límite mensual; vincular un gasto a una suscripción o distribuir un pago de deuda | El modelo controla período, duplicados y componentes; la ejecución desde WinForms está pendiente |
| CU-05 · Consultar posición | Titular · RF-007 | Consultar saldos, flujos y obligaciones a partir de operaciones registradas | Vistas disponibles y casos sintéticos verificados; reportes previstos |
| CU-06 · Preparar o migrar | Mantenimiento · RF-008 | Identificar base nueva, V2 compatible o V1 admisible, aplicar los scripts correspondientes y verificar integridad | Inicializador integrado en el arranque y probado con bases temporales |
| CU-07 · Corregir | Titular · RF-011 y RF-013 | Seleccionar una operación vigente, revisar datos, justificar y confirmar | Se guarda una revisión o se conserva íntegro el estado anterior |
| CU-08 · Recuperar catálogo | Titular · RF-012 | Filtrar inactivos, seleccionar y reactivar | El registro vuelve a estar disponible con su identidad anterior |
