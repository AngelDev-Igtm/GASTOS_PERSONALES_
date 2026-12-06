# Requerimientos y aceptación

Estado al cierre del día 1. «SQLite» significa que el almacenamiento o cálculo existe y todavía requiere integración con la aplicación.

| ID | Requerimiento | Prioridad | Criterio verificable | Estado |
|---|---|---|---|---|
| RF-001 | Acceso local individual | Alta | Crear un único usuario y verificar credenciales mediante PBKDF2 con salt aleatorio | Restricción de usuario en SQLite; autenticación pendiente |
| RF-002 | Registrar cuentas y movimientos | Alta | Asociar importe positivo a titular, cuenta, categoría, método y fecha válida | SQLite; pantallas y servicios pendientes |
| RF-003 | Transferir entre cuentas propias | Alta | Disminuir origen, aumentar destino e impedir el mismo origen/destino | SQLite probado |
| RF-004 | Administrar presupuestos | Media | Un límite positivo por usuario, categoría de gasto y período | SQLite; integración pendiente |
| RF-005 | Registrar suscripciones | Media | Un pago por suscripción y período, ligado a un único movimiento | SQLite probado |
| RF-006 | Gestionar préstamos | Alta | Separar capital, interés y costos e impedir pagos superiores a lo pactado | SQLite probado |
| RF-007 | Consultar resultados | Media | Obtener saldo, flujo de ingresos/gastos, deuda y pagos | Cuatro vistas; reportes pendientes |
| RF-008 | Inicializar y migrar | Alta | Instalar 35 filas de referencia y obtener el mismo esquema al migrar una v1 admisible | Probado con bases sintéticas |
| RNF-001 | Plataforma de escritorio | Alta | Compilar los cuatro proyectos para .NET Framework 4.8 en Windows | Verificado en VS Community 2026; VS 2022 pendiente |
| RNF-002 | Integridad monetaria | Alta | Almacenar céntimos enteros, activar FK y agrupar operaciones relacionadas en transacciones | SQLite y pruebas; conversión decimal y servicios pendientes |
| RNF-003 | Confidencialidad | Alta | Consultas parametrizadas, credenciales derivadas y exclusiones de datos personales en Git | Parámetros en pruebas y exclusiones activos; autenticación pendiente |
| RNF-004 | Mantenibilidad | Alta | CORE independiente, proyectos compilables y pruebas paralelas aisladas | Verificado |
| RNF-005 | Localización | Media | Idioma español, moneda PEN y tema oscuro | Configuración sembrada; presentación pendiente |
| RNF-006 | Recuperación | Media | Restaurar una copia consistente en un entorno separado | Estrategia propuesta; ejecución pendiente |

## Actores y casos de uso principales

El **titular local** es el único actor funcional. El **desarrollador o responsable de mantenimiento** prepara el esquema y verifica migraciones en entornos separados. SQLite es un componente interno.

| Caso | Actor y requisito | Precondición y recorrido previsto | Resultado y disponibilidad |
|---|---|---|---|
| CU-01 · Acceder | Titular · RF-001 | Con usuario registrado, introducir credenciales y verificar el derivado almacenado | Acceso concedido o rechazado; flujo de autenticación planificado |
| CU-02 · Registrar una operación | Titular · RF-002 | Elegir cuenta abierta, fecha, categoría y método; registrar el importe | El saldo incorpora el movimiento; reglas en SQLite, pantalla pendiente |
| CU-03 · Mover fondos | Titular · RF-003 | Seleccionar dos cuentas propias distintas, fecha e importe | Un traspaso modifica ambos saldos sin afectar el flujo de ingresos y gastos; probado en TESTS |
| CU-04 · Planificar y pagar | Titular · RF-004 a RF-006 | Asignar límite mensual; vincular un gasto a una suscripción o distribuir un pago de deuda | El modelo controla período, duplicados y componentes; la ejecución desde WinForms está pendiente |
| CU-05 · Consultar posición | Titular · RF-007 | Consultar saldos, flujos y obligaciones a partir de operaciones registradas | Vistas disponibles y casos sintéticos verificados; reportes previstos |
| CU-06 · Preparar o migrar | Mantenimiento · RF-008 | Identificar base nueva o v1 admisible, aplicar los scripts correspondientes y verificar integridad | V2 válida; ruta de prueba automatizada, inicializador productivo pendiente |
