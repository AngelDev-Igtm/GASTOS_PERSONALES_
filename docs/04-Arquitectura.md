# Arquitectura

```mermaid
flowchart LR
    UI["Windows Forms"] --> CORE
    UI --> DATA
    DATA --> CORE
    TESTS --> CORE
    TESTS --> DATA
    TESTS -->|verifica en memoria| SQLite
    DATA -->|conexión local| SQLite
```

| Carpeta / proyecto | Responsabilidad | Estado |
|---|---|---|
| GASTOS PERSONALES | Entrada STA, formulario y controles WinForms | Registro, acceso y principal |
| GastosPersonales.CORE | Modelos, interfaces, servicios, validadores y excepciones | Servicio de autenticación, política de credenciales y sesión |
| GastosPersonales.DATA | Conexiones, repositorios y migraciones | Biblioteca 4.8 con referencia a CORE y proveedor SQLite |
| GastosPersonales.TESTS | UnitTests para comparaciones puras, IntegrationTests para el motor, TestHelpers para preparar y cerrar conexiones | MSTest 4.0.2, C# 7.3, destino net48 |
| database | Scripts oficiales y esquema histórico reconstruido en versions | Fuente de SQL para pruebas y documentación |
| docs | Análisis, diseño y evidencia técnica | Documentación de los días 1 y 2 |

CORE mantiene las reglas de dominio independientes de la interfaz y el almacenamiento. DATA referencia CORE e implementa el contrato de repositorio. ContextoAplicacion compone una instancia de AutenticacionService por ejecución. Los proyectos productivos usan el formato clásico; TESTS utiliza Microsoft.NET.Sdk y comparte el mismo framework objetivo.

System.Data.SQLite.Core 1.0.119.0 proporciona el ensamblado administrado y los binarios nativos por arquitectura. TESTS referencia el activo ya restaurado por DATA y copia ambos binarios a su salida. Los scripts se copian desde database en cada compilación. Esta decisión permite probar los archivos entregados y evita mantener copias de SQL en C#.

## Organización y principios de objetos

La presentación organiza formularios y controles en Forms y UserControls. CORE concentra la autenticación en Models, Interfaces, Services y Validators. DATA sitúa la conexión e inicialización en Database y el acceso a Usuario en Repositories. Los archivos SQL oficiales se mantienen en la carpeta database de la raíz. La estructura define responsabilidades para las siguientes etapas.

Usuario recibe las tres partes de la credencial en el constructor y las expone para lectura. AutenticacionService depende de dos interfaces de CORE. DATA implementa la persistencia con UsuarioRepository. Un formulario protegido solo recibe SesionUsuario, sin acceso a las credenciales almacenadas.

## Flujo de información previsto

```mermaid
sequenceDiagram
    actor T as Titular
    participant F as Formulario
    participant S as Servicio de CORE
    participant R as Repositorio de DATA
    participant B as SQLite
    T->>F: Introduce la operación
    F->>S: Entrega datos para validar
    S->>R: Solicita guardar por el contrato de CORE
    R->>B: Ejecuta comandos parametrizados en transacción
    B-->>R: Confirma o comunica una restricción
    R-->>S: Devuelve resultado
    S-->>F: Informa el resultado al titular
```

## Arranque y sesión del día 2

```mermaid
flowchart TD
    A[Inicializar SQLite] --> B{Existe titular}
    B -->|No| R[Registro]
    B -->|Sí| L[Inicio de sesión]
    R -->|Alta confirmada| L
    L -->|Credenciales válidas| P[Principal]
    P -->|Cerrar sesión y confirmar| L
```

Un único `ApplicationContext` administra el bucle de mensajes. Al cambiar de pantalla asigna el nuevo `MainForm` antes de cerrar el anterior. Así, cerrar una pantalla sustituida no termina la aplicación. Cerrar la pantalla activa finaliza el bucle y limpia la sesión. La pantalla principal recibe únicamente la identidad de sesión. Los constructores públicos sin dependencias sirven al diseñador.

El inicializador y la derivación de contraseñas trabajan fuera del hilo visual. Los eventos copian los valores de los controles antes de iniciar el trabajo y actualizan la interfaz al regresar al hilo STA. Durante el intento, los formularios impiden el reenvío y el cierre ordinario. El acceso inválido recibe un mensaje genérico y una espera temporal progresiva de hasta tres segundos. Un fallo de almacenamiento tiene un mensaje distinto y no expone la excepción al titular.

### Seguridad local

La autenticación controla el acceso por la interfaz. El archivo SQLite y sus respaldos siguen siendo legibles para quien tenga permisos de archivo. La confidencialidad en disco depende de Windows y de las medidas de protección del equipo. Cada conexión verifica las claves foráneas y el repositorio parametriza las entradas.

## Recorrido financiero del día 3

FrmPrincipal notifica la selección al contexto. Este abre FrmFinanzas de forma modal con la fábrica de conexiones y la autenticación compartida. El formulario configura los controles por módulo e inyecta repositorios concretos en servicios que dependen de interfaces de CORE. Cada operación consulta la sesión vigente.

En DATA, ControlEscrituraFinanciera comparte conexión y transacción Serializable con la inserción. Se leen titular, actividad, fechas y saldo, se calcula el resultado con aritmética comprobada y se contrasta con la vista antes de confirmar. Al salir sin confirmar se revierte la transacción. Los cambios de catálogo condicionan la edición a que el registro siga activo. Si falla la recarga después de guardar, la interfaz informa que la escritura ya se realizó para evitar reintentos duplicados.

## Rectificación en V3

La grilla conserva la versión leída. CORE valida los datos y el motivo. DATA abre una transacción Serializable antes de leer la operación vigente. RectificacionFinanciera comprueba referencias, vigencia y titular, actualiza con condición de versión y verifica la evidencia que escribió el trigger. Reconstruye las cuentas y compara sus resultados con VW_SaldoCuenta antes de confirmar. Si se descarta la transacción, también desaparece la revisión generada.

ControlCatalogo concentra edición y cambios de estado. Solo los tres repositorios proporcionan nombres de tabla y clave. Los datos de entrada se parametrizan. Los formularios presentan errores de negocio, mantienen los campos tras un rechazo y distinguen el fallo de consulta posterior al guardado. La auditoría local no constituye un registro firmado frente a un administrador del archivo.


## Día 4 · Planificación y consultas

```mermaid
flowchart LR
    ContextoAplicacion --> FrmPrincipal
    FrmPrincipal --> FrmPlan
    FrmPlan --> EditorPlan
    FrmPrincipal --> FrmReportes
    FrmPrincipal --> PlanService
    FrmPlan --> PlanService
    FrmReportes --> PlanService
    PlanService --> AutenticacionService
    PlanService --> PlanValidator
    PlanService --> IPlanRepository
    PlanRepository -. implementa .-> IPlanRepository
    PlanRepository --> MovimientoRepository
    PlanRepository --> RectificacionFinanciera
    PlanRepository --> SQLite[(SQLite V4)]
```

El contexto compone el servicio después de autenticar. Cada llamada exige el titular de la sesión. El editor trabaja sobre una copia del registro e incluye la versión leída. La interfaz envía datos de negocio, nunca SQL. Los formularios se abren de forma modal y al cerrarlos se actualiza Inicio.

En el día 4 PlanRepository se dividía en tres archivos parciales para separar el mantenimiento, los pagos y la consulta. La unidad interna conserva conexión, transacción y titular durante toda la petición. El cobro llama a la misma escritura de movimientos del día 3 y la rectificación reutiliza la reconstrucción histórica. Las excepciones interrumpen la operación y la eliminación de la transacción sin confirmar provoca la reversión.

ConsultasPlan obtiene una instantánea de lectura por consulta. Lee saldos, catálogos y operaciones por separado, agrupa consumo por categoría y período y agrega únicamente los costos financieros de los pagos de préstamos. InformeFinanciero aplica filtros y totales en memoria. Este diseño favorece la coherencia en un archivo personal. Es necesario medir tiempos y memoria con historiales extensos antes de decidir sobre paginación o agregaciones adicionales en SQLite.

### Revisión de calidad del día 4

**Concurrencia en V4.** El constructor de Pago recibe una suscripción o un préstamo de la consulta. Conserva identidad, nombre y versión. El préstamo incluye una revisión derivada de la suma de `1 + version` de todos sus abonos, incluso los anulados. Un alta añade una unidad. Cada rectificación o anulación la incrementa. Esta propiedad depende del bloqueo del borrado físico y del incremento obligatorio de versión. El valor se contrasta dentro de la transacción de escritura. La lectura obsoleta se rechaza y el titular decide si inicia un nuevo abono después de actualizar.

**Conflictos de escritura.** En PagosPlan, no encontrar la suscripción y encontrar otra versión generan mensajes distintos. En un abono, ExigirPagosVigentes distingue el cambio de la revisión de pagos del cambio en el contrato. La sesión debe volver a leer los datos antes de enviar otra operación. Las pruebas de dos escritores solo aceptan el conflicto previsto para el caso. Un bloqueo de SQLite o un fallo de almacenamiento debe hacer fallar el ensayo.

**Calendario heredado.** La consulta calcula el último período vigente del servicio. Inicio, la acción de cobro y el editor utilizan la propiedad RequiereFecha. La fecha se puede completar si falta o ya quedó cubierta. El repositorio impone la condición definitiva dentro de la transacción y exige un mes posterior a los pagos heredados. Un pago vigente con calendario acreditado conserva su protección.

**Precisión.** Los editores financieros comparten ConversorMonetario.LeerSoles. Se revisa la cantidad de decimales antes de analizar el texto para evitar que una cadena muy larga pierda precisión. Las consultas y el inicializador rechazan componentes o saldos negativos y totales que SQLite haya promovido a REAL.

**Experiencia de uso.** Un cambio de filtro retira los resultados anteriores. Las confirmaciones identifican la operación y muestran los importes pertinentes. Si la escritura termina y la recarga falla, FrmPlan informa del guardado y retira los datos obsoletos. El estado de filtros y los fallos de lectura no deshacen un cambio confirmado.

**Costo de las consultas.** CalcularFlujo recorre las partidas filtradas una vez para sumar ingresos y gastos. El ordenamiento se reserva para las listas de detalle. Los pagos se asocian a los contratos ya materializados y se agrupan las revisiones por préstamo. Se sigue leyendo el historial completo en el hilo de la interfaz. La [medición con 10.000 movimientos](07-Pruebas.md#rendimiento-con-10000-movimientos) separa la materialización y el cálculo del tiempo de actualizar Reportes hasta el repintado solicitado. En el día 5 se midieron memoria y desplazamiento en el entorno de ensayo. Falta el equipo de destino.

## Ejecución de la candidata del día 5

```mermaid
sequenceDiagram
    actor T as Titular
    participant F as Editor WinForms
    participant C as Servicio CORE
    participant D as Repositorio DATA
    participant S as SQLite V5
    T->>F: Guardar, anular o eliminar
    F->>C: Validar sesión y solicitud
    C->>D: Ensayar operación
    D->>S: Transacción con validaciones y auditoría
    S-->>D: Resultado
    D->>S: ROLLBACK
    alt Operación válida
        F->>T: Mostrar consecuencias
        T->>F: Confirmar
        F->>C: Reenviar operación
        C->>D: Releer versiones y saldos
        D->>S: Confirmar solo si sigue siendo válida
        S-->>F: Recargar lista
    else Rechazo
        F-->>T: Explicar la corrección
    end
```

El editor de operaciones y el de planificación llaman a `PrevalidacionFinanciera.Comprobar`. El indicador es local al hilo y se restablece en un bloque finally. El ensayo ejecuta la misma operación síncrona y finaliza la transacción con reversión. No se conserva ningún bloqueo durante la confirmación. El alcance del mecanismo se limita a estos repositorios y no debe extenderse a acciones asíncronas, escritura de archivos o cambios de credenciales. El doble recorrido tiene un costo que se debe medir con historiales largos.

`PlanRepository` comparte la unidad transaccional entre el plan, sus pagos y las bajas. `BajasFinancieras.cs` conserva la imagen generada por V5. La consulta de revisiones suma los pasos de abonos existentes y los ya eliminados. Se vuelve a recorrer la secuencia de todas las cuentas afectadas para descartar descubiertos intermedios y conciliar el resultado con la vista.

El contexto crea Configuración solo con sesión. CORE verifica la clave vigente y solicita un cambio condicionado mediante `IActualizacionCredenciales`. DATA compara hash, salt e iteraciones anteriores en el UPDATE. Un cambio concurrente cancela la sustitución. La pantalla limpia las entradas, desactiva botones durante el trabajo y vuelve al acceso al caducar la sesión. Las operaciones largas de Configuración se ejecutan fuera del hilo gráfico.

La recuperación reutiliza el inicializador y su verificador sobre un archivo de trabajo. El proveedor copia páginas con bloqueo exclusivo sobre el destino. El [manual operativo](15-ManualDeInstalacion.md) identifica los límites de confianza y las copias preventivas. Los archivos no están cifrados.

Reportes reutiliza el informe de apertura para poblar los filtros y el primer resultado. Las siguientes consultas vuelven a leer la base. El panel Inicio se renueva al cerrar cada módulo modal. La carga completa y el repintado siguen siendo síncronos. Véanse [mediciones y límites](14-PruebasFinales.md).
