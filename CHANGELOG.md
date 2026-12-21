# Historial de cambios

## Unreleased

### 20 de diciembre de 2026 · Cierre administrativo del día 5

- El propietario aprobó las pruebas manuales de FINANCE y las regresiones funcionales de Inicio. La candidata evaluada fue AceptacionDia5-03.
- Se cotejaron los cuatro TRX finales. Los mismos 190 casos pasaron en Debug y Release para x86 y x64, con 760 resultados aprobados y ninguna omisión.
- Permanecen abiertos los [riesgos y límites del cierre](docs/13-CierreDia5.md), incluida la auditoría especializada. La entrega permanece privada, sin etiqueta ni publicación oficial.

### Día 5 · Indicadores de Inicio

- FrmFinanzas y FrmPlan notifican las escrituras confirmadas a Inicio, incluidos los cambios desde la ventana secundaria de pagos. Se mantiene la nueva lectura al regresar. No cambian las vistas, la moneda ni el período del flujo.
- Se añadieron tres ciclos financieros independientes y una prueba con botones y confirmaciones modales. El propietario confirmó la aprobación de las regresiones BUG-003 a BUG-006.

### Día 5 · Estabilización para aceptación privada

- Se añadió `--pruebas` con base y copias separadas, título de ensayo y restricción de directorio para las copias.
- FINANCE reserva cada perfil hasta salir. El sistema operativo libera la reserva al terminar el proceso.
- El último respaldo manual verificado queda vinculado a la ruta y al usuario de Windows mediante un comprobante local protegido por DPAPI. El cambio de contraseña lo revoca. La recuperación por daño físico exige autenticación, conserva el original, intenta revertir un fallo posterior y vuelve al acceso.
- Cinco regresiones adicionales cubren procedencia, reversión, cambio de clave, aislamiento y exclusión entre procesos. Se conserva SQLite V5 y el proveedor existente.

### Día 5 · Candidata local del 19 de diciembre de 2026

- Se verifica la operación antes de confirmar y se repiten los controles dentro de la escritura. Se distinguen eliminación permanente, anulación y desactivación.
- SQLite V5 separa las identidades de la auditoría de las operaciones activas. Mantiene los vínculos protegidos, conserva las revisiones al retirar filas y evita reutilizar identificadores.
- Configuración incorpora cambio de contraseña, creación de copias privadas y restauración con copia preventiva, migración en un área temporal y recuperación ante fallo.
- Reportes reutiliza la primera consulta al abrir. Las grillas financieras ajustan el tamaño según las celdas visibles. El diagnóstico de la candidata usa un perfil temporal.
- Se amplían las [pruebas](docs/14-PruebasFinales.md) de 163 a 180 casos. Las cuatro configuraciones suman 720 ejecuciones aprobadas. Véanse las [condiciones pendientes](docs/13-CierreDia5.md) y el [procedimiento local](docs/15-ManualDeInstalacion.md).

### Día 4 · Cierre administrativo del 13 de diciembre de 2026

- Se registran en `master` los cinco módulos, SQLite V4, las correcciones de la auditoría y FIL-01. El [inventario del día 4](docs/12-CierreDia4.md#archivos-de-la-intervención) comprende 30 archivos modificados y 20 nuevos.
- Se cotejaron los cuatro TRX finales y la huella de las fuentes. Las 652 ejecuciones aprobadas corresponden a 163 casos en cada configuración. Las 90 evidencias locales incluyen intentos fallidos e interrumpidos y quedan fuera de Git.
- Se conservan las limitaciones de calendario y los [pendientes de revisión](docs/12-CierreDia4.md#pendientes-clasificados-para-el-día-5). El día 5 aún no había comenzado en ese cierre. La aceptación y cualquier publicación requieren decisión del propietario.

### Día 4 · Corrección final de FIL-01

- Presupuestos admite el año completo, un mes exacto en formato AAAA-MM o el campo vacío. Una entrada inválida retira las filas y muestra el formato esperado.
- Se añadieron seis regresiones de filtros, incluida la recarga combinada con identificador y categoría. La matriz posterior a FIL-01 aprobó 163 casos por configuración, con 652 ejecuciones sin fallos ni omisiones.
- Se limpiaron exclusivamente espacios finales en el diseñador y el recurso de FrmPrincipal. El [informe de cierre](docs/12-CierreDia4.md#corrección-final-de-fil-01) conserva las verificaciones previas, las nuevas evidencias y los pendientes de aceptación.

### Día 4 · Planificación, deuda y consultas locales

- Se incorporaron presupuestos mensuales con alertas, servicios con vencimiento por calendario y préstamos recibidos con deuda por componente. Cada pago requiere una acción del titular.
- Inicio y Reportes comparten los importes vigentes. El cálculo separa transferencias y capital de los intereses y costos pagados.
- Se añadió la migración incremental V3 a V4 autorizada. El inicializador verifica copias de las bases existentes, catálogo, integridad, saldos, deuda y vínculos. Se conservan los scripts históricos.
- Se añadieron pruebas de calendario, concurrencia, auditoría, reversión, conciliación y navegación. En la matriz inicial, las cuatro configuraciones aprobaron los 121 casos previos y los 25 nuevos, con 584 ejecuciones sin fallos ni omisiones. Véanse los [resultados y pendientes](docs/12-CierreDia4.md).

### Día 4 · Auditoría extraordinaria del 13 de diciembre de 2026

- Se unificó la entrada con coma o punto y se invalidaron los resultados anteriores al modificar filtros. Se protegió el calendario de servicios heredados y se corrigió el bloqueo del editor cuando el período ya estaba pagado.
- Se rechazaron los abonos basados en pagos desactualizados, las solicitudes anteriores a un cambio de precio y los totales de deuda fuera del rango entero. La suscripción distingue un cambio de versión de un registro ausente.
- Se conservaron los resultados fallidos e interrumpidos. Tres tandas habían agotado la espera antes de guardar. Se probaron hilos dedicados sin ampliar los 20 segundos y se verificó la respuesta exacta del segundo escritor.
- Las cuatro configuraciones aprobaron 157 pruebas cada una, con 628 ejecuciones sin fallos ni omisiones en la matriz anterior a FIL-01. Se midieron por separado la lectura del informe y la respuesta de la cuadrícula con 10.000 movimientos sintéticos. Continúan pendientes la revisión manual y la aceptación del propietario. Véanse las [evidencias](docs/07-Pruebas.md#auditoría-extraordinaria-del-13-de-diciembre-de-2026).

### Día 3 · Cierre técnico y administrativo del 12 de diciembre de 2026

- Se integraron el núcleo financiero y la corrección extraordinaria del CRUD en un único cierre con SQLite V3.
- Los cuatro TRX finales acreditan 121 pruebas aprobadas por configuración y 484 ejecuciones sin fallos ni omisiones. El cotejo por nombre conserva los 94 casos del primer cierre.
- Quedan pendientes las verificaciones manuales de los cinco módulos y del diseñador de Visual Studio. Este registro de desarrollo permanece en Unreleased.

### Día 3 · Corrección extraordinaria

- Actualización a SQLite V3 con respaldos verificados, secuencia compartida y auditoría de operaciones. Se conservan las definiciones históricas V1 y V2.
- Rectificación y anulación con control de versión y reconstrucción de los saldos afectados. Protección de pagos vinculados.
- Reactivación, edición de apertura sin historial, eliminación condicionada y saldo cero para nuevas bajas de cuentas.
- [Matriz funcional, pruebas y límites](docs/11-CorreccionCRUD.md).

### Día 3 · Operaciones en soles

- Gestión de cuentas, categorías y métodos de pago con desactivación e historial.
- Registro de ingresos, gastos y transferencias con validación transaccional de saldos. Esta primera etapa utilizó SQLite V2, que se conserva como origen de la migración a V3.
- Pruebas de precisión, concurrencia, reversión y navegación. [Detalle técnico](docs/10-CierreDia3.md)

### Día 2 · Acceso local

- Inicialización automática de SQLite, alta del único titular, inicio y cierre de sesión desde Windows Forms.
- Navegación con un contexto de aplicación, PBKDF2-HMAC-SHA256 y pantalla principal protegida con áreas financieras pendientes.
- Pruebas STA del recorrido con SQLite temporal, reapertura y rechazo del acceso sin sesión. [Informe de cierre](docs/09-CierreDia2.md)

### Incorporado

- Solución SLNX con presentación Windows Forms, CORE, DATA y TESTS para .NET Framework 4.8. La presentación dispone de un formulario inicial.
- Proveedor System.Data.SQLite.Core 1.0.119.0 en DATA. Esquema v2 con 12 tablas STRICT, 10 índices explícitos, 17 triggers y 4 vistas.
- Reconstrucción v1 para pruebas de migración. La migración comprueba versión, claves foráneas activas y ausencia de movimientos. La semilla aporta 35 registros de catálogo y configuración.
- Configuración de Git para Visual Studio, datos privados y respaldos. AGENTS.md establece las instrucciones de trabajo y el cronograma.

### Corregido y verificado

- TESTS utiliza net48, C# 7.3, MSTest 4.0.2 y carpetas de pruebas y auxiliares. Se sustituyó el método de plantilla por casos con aserciones y se eliminaron reglas duplicadas de exclusión de Git.
- Se corrigió la copia de las bibliotecas SQLite nativas a la salida de TESTS. Las ejecuciones x64 y x86 verificaron el motor 3.46.1.
- Se añadió una comparación de todas las filas y columnas de la semilla antes y después de migrar. El cierre registró 17 pruebas aprobadas por arquitectura, sin fallidas ni omitidas.

### Documentado

- Alcance, requerimientos, reglas, arquitectura, modelo relacional y diccionario de datos con ejemplos sintéticos.
- Casos ejecutados, relación con los 20 criterios de aceptación y comandos reproducibles de compilación y pruebas en el README. Al cierre del día 1 quedaban pendientes la carga desde WinForms y la compilación directa en Visual Studio 2022.
