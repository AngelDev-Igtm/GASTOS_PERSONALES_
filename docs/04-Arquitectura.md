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
