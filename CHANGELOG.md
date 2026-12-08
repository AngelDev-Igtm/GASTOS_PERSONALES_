# Historial de cambios

## Unreleased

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
