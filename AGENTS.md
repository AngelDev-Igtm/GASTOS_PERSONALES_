\# AGENTS.md



\## Información del proyecto



\- Proyecto: GASTOS PERSONALES.

\- Desarrollador: Angel Eloy Marin Diaz.

\- Tipo: Aplicación de escritorio para finanzas personales.

\- Modalidad: Un único usuario local.

\- Idioma: Español.

\- Moneda: PEN.

\- Tema: Oscuro.



\## Tecnologías



\- C#.

\- Windows Forms.

\- .NET Framework 4.8.

\- Visual Studio 2026. C# compatible con 7.3.

\- SQLite.

\- System.Data.SQLite.Core.

\- MSTest.

\- Git y GitHub.



\## Arquitectura



\- GASTOS PERSONALES: capa de presentación.

\- GastosPersonales.CORE: modelos, interfaces, servicios y validaciones.

\- GastosPersonales.DATA: conexiones, repositorios y migraciones.

\- GastosPersonales.TESTS: pruebas automatizadas.



CORE no debe depender de DATA ni de la presentación.



\## Base de datos



Base verificada al cierre del día 3: SQLite V3.



\- 15 tablas STRICT.

\- 11 índices explícitos.

\- 46 triggers.

\- 5 vistas.

\- 35 registros iniciales.



V3 incorpora AuditoriaFinanciera, CambioCatalogo, OrdenFinanciero y VW_Dependencia. Las vistas financieras excluyen anulaciones. El cierre del día 3 registró 121 casos por configuración y 484 ejecuciones aprobadas.

Día 4: SQLite V4 añade RegistroServicio y RevisionPlan, versiones y anulaciones. Conserva el historial de pagos, el orden y la protección de vínculos. El inventario verificado comprende 17 tablas STRICT, 12 índices explícitos, 65 triggers y 5 vistas. Se mantienen 35 filas iniciales de referencia. La matriz inicial del día 4 verificó 146 casos por configuración y 584 ejecuciones aprobadas con datos sintéticos. La auditoría ampliada conserva esos 146 casos y añade 11. El cierre administrativo del 13 de diciembre de 2026 incorpora FIL-01 y seis regresiones adicionales. Se verificaron 163 casos en cada combinación de Debug y Release con x86 y x64, con 652 ejecuciones aprobadas. Las 90 evidencias TRX se conservan localmente, fuera de Git. Las matrices, las incidencias y las limitaciones se documentan en docs/07-Pruebas.md y docs/12-CierreDia4.md.

Scripts oficiales:



\- database/schema.sql

\- database/migration\_001\_to\_002.sql

\- database/migration\_002\_to\_003.sql

\- database/versions/schema\_v1.sql

\- database/migration\_003\_to\_004.sql

\- database/seed.sql

\- database/verify.sql



\## Reglas financieras



\- Almacenar los importes monetarios en céntimos enteros en SQLite.

\- Utilizar decimal en C# para los importes monetarios.

\- No considerar préstamos como ingresos ganados.

\- No considerar transferencias propias como ingresos ni gastos.

\- Considerar los intereses y comisiones como gastos financieros.

\- Evitar duplicar los pagos de suscripciones.

\- Conservar los importes históricos.

\- Calcular los saldos a partir de las operaciones.

\- Utilizar transacciones para operaciones relacionadas.



\## Seguridad



\- Utilizar consultas parametrizadas.

\- Proteger las contraseñas mediante PBKDF2 con salt aleatorio.

\- Habilitar claves foráneas en cada conexión SQLite.

\- No publicar bases de datos personales, contraseñas ni respaldos.

\- No acceder a archivos externos al repositorio sin autorización.



\## Normas de desarrollo



\- Aplicar programación orientada a objetos.

\- Aplicar principios SOLID cuando corresponda.

\- Mantener separación de responsabilidades.

\- Evitar duplicación de código.

\- Utilizar nombres descriptivos.

\- Validar los datos antes de almacenarlos.

\- Manejar correctamente las excepciones.

\- Mantener compatibilidad entre proyectos.



\## Permisos del agente



Antes de implementar cambios:



1\. Analizar los archivos existentes.

2\. Identificar los problemas.

3\. Proponer soluciones.

4\. Identificar los archivos afectados.

5\. Presentar un plan.

6\. Esperar autorización expresa del desarrollador.



Sin autorización está prohibido:



\- Crear, modificar o eliminar archivos.

\- Instalar dependencias.

\- Ejecutar compilaciones.

\- Ejecutar scripts SQL o migraciones.

\- Modificar bases de datos.

\- Realizar commits o push.

\- Cambiar la arquitectura del proyecto.



Después de recibir autorización, implementar únicamente los cambios aprobados, explicar el código y presentar las pruebas correspondientes.



\## Objetivo educativo



El desarrollador debe comprender el funcionamiento del código y las decisiones técnicas. No implementar funcionalidades completas sin explicar su funcionamiento.



\## Cronograma



\- Día 1: análisis, diseño, configuración y base de datos.

\- Día 2: conexión SQLite y autenticación.

\- Día 3: cuentas y movimientos.

\- Día 4 · Cierre administrativo en master. Presupuestos, suscripciones, préstamos, Inicio, reportes, SQLite V4 y auditoría de calidad.

\- Día 5 · Sin iniciar. Quedan pendientes almacenamiento seguro, restauración integral, concurrencia entre procesos, rendimiento, revisión visual y pruebas manuales. La aceptación del producto y la autorización para publicar corresponden al propietario.



No adelantar funcionalidades de otros días sin autorización.

## Mensajes de commit

Escribir todos los mensajes de commit en español, con una descripción clara, profesional y específica del cambio. Omitir los emojis y los prefijos de tipo como feat, fix, chore, docs, refactor, test, build o style. El proyecto no utiliza Conventional Commits.
