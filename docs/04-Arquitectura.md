# Arquitectura

```mermaid
flowchart LR
    UI["Windows Forms"] --> CORE
    UI --> DATA
    DATA --> CORE
    TESTS --> CORE
    TESTS --> DATA
    TESTS -->|verifica en memoria| SQLite
    DATA -. conexión productiva prevista .-> SQLite
```

| Carpeta / proyecto | Responsabilidad | Estado |
|---|---|---|
| GASTOS PERSONALES | Entrada STA, formulario y controles WinForms | Formulario inicial |
| GastosPersonales.CORE | Modelos, interfaces, servicios, validadores y excepciones | Biblioteca 4.8 preparada |
| GastosPersonales.DATA | Conexiones, repositorios y migraciones | Biblioteca 4.8 con referencia a CORE y proveedor SQLite |
| GastosPersonales.TESTS | UnitTests para comparaciones puras, IntegrationTests para el motor, TestHelpers para preparar y cerrar conexiones | MSTest 4.0.2, C# 7.3, destino net48 |
| database | Scripts oficiales y esquema histórico reconstruido en versions | Fuente de SQL para pruebas y documentación |
| docs | Análisis, diseño y evidencia técnica | Documentación del día 1 |

CORE mantiene las reglas de dominio independientes de la interfaz y el almacenamiento. DATA referencia CORE para implementar posteriormente sus contratos. La presentación puede componer servicios y dependencias en el arranque. Los proyectos productivos usan el formato clásico; TESTS utiliza Microsoft.NET.Sdk y comparte el mismo framework objetivo.

System.Data.SQLite.Core 1.0.119.0 proporciona el ensamblado administrado y los binarios nativos por arquitectura. TESTS referencia el activo ya restaurado por DATA y copia ambos binarios a su salida. Los scripts se copian desde database en cada compilación. Esta decisión permite probar los archivos entregados y evita mantener copias de SQL en C#.

## Organización y principios de objetos

La presentación organiza formularios y controles en Forms y UserControls. CORE prevé Models, Interfaces, Services, Validators y Exceptions. DATA prevé Database, Repositories y Migrations. Los archivos SQL oficiales se mantienen en la carpeta database de la raíz. La estructura define responsabilidades para las siguientes etapas.

Se prevé encapsular las invariantes en modelos y validadores, exponer contratos de acceso mediante interfaces de CORE e implementar la persistencia en DATA. Esto permite sustituir una implementación sin acoplar la lógica de negocio a un formulario. Hoy la encapsulación se observa en BaseSintetica: el auxiliar administra la conexión de prueba y libera sus recursos mediante IDisposable.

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

## Manejo de excepciones y seguridad previstos

La interfaz deberá distinguir datos inválidos, rechazo de una regla y fallo de almacenamiento. DATA deberá revertir una operación compuesta ante el primer error, liberar la conexión y conservar la causa técnica para diagnóstico. La interfaz informará al titular de la acción que puede corregir. Los diagnósticos deben omitir contraseñas, derivados y datos financieros.

Cada conexión productiva deberá habilitar FK. Los valores de entrada viajarán como parámetros y la autenticación usará PBKDF2 con salt aleatorio. Los ensayos actuales verifican conexión y restricciones en TESTS. La integración desde WinForms y la compilación directa con Visual Studio 2022 siguen pendientes.
