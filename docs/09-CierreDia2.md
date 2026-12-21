# Cierre técnico del día 2 · GASTOS PERSONALES

## Estado inicial y alcance

La base de partida incluía el esquema V2, el inicializador, el repositorio del titular, el hasher, la sesión y 76 pruebas. El formulario de registro y sus recursos estaban diseñados, con la casilla de visibilidad ya conectada. El arranque abría el registro directamente. La continuación encontró guardados los tres formularios, el contexto de aplicación, la batería ampliada y la guía de uso. El diseñador de Principal todavía deshabilitaba las ocho opciones futuras a pesar de que su manejador informativo ya existía.

## Flujo entregado

1. El punto de entrada conserva `--diagnostico-sqlite`. En el arranque ordinario crea `ContextoAplicacion` con una fábrica de conexiones. La producción usa la ubicación configurada por la infraestructura; las pruebas inyectan una ruta temporal.
2. Un único servicio de autenticación acompaña todo el ciclo. Tras verificar o inicializar SQLite, la existencia del titular decide entre registro y acceso.
3. Registro captura los campos en el hilo visual, deshabilita el envío y llama a CORE fuera del hilo visual. Una inserción exitosa abre Login con una confirmación. Una carrera que pierde contra otro registro permite continuar al acceso conservando la cuenta ganadora.
4. Login rechaza los intentos incorrectos, limpia la contraseña y restablece los controles. La espera progresiva de uno a tres segundos se limita a esa ventana. Un fallo técnico tiene un mensaje distinto del rechazo de credenciales.
5. Principal solo se abre con sesión. Presenta identidad, fecha local, indicadores vacíos y módulos futuros. Las ocho opciones del menú muestran un aviso informativo. No crean ni calculan operaciones financieras.
6. Tras confirmar el cierre de sesión aparece un Login nuevo. Cerrar la ventana activa termina el bucle. El contexto sustituye `MainForm` antes de cerrar el anterior para evitar terminar la aplicación durante una transición.

## Inventario de esta intervención excepcional

| Tipo | Archivos relativos al proyecto correspondiente |
|---|---|
| Nuevos en WinForms | `ContextoAplicacion.cs`, `Forms/FrmLogin.cs`, `Forms/FrmLogin.Designer.cs`, `Forms/FrmLogin.resx`, `Forms/FrmPrincipal.cs`, `Forms/FrmPrincipal.Designer.cs`, `Forms/FrmPrincipal.resx` |
| Modificados en WinForms | `Program.cs`, `GASTOS PERSONALES.csproj`, `Forms/FrmRegistro.cs`, `Forms/FrmRegistro.Designer.cs` y espacios finales en `Properties/Resources.Designer.cs` |
| Modificados en CORE | `Models/Usuario.cs`, `Services/PasswordHasher.cs`, `Services/AutenticacionService.cs`, `Validators/UsuarioValidator.cs` |
| Modificado en DATA | `Repositories/UsuarioRepository.cs` |
| TESTS | Nuevo `IntegrationTests/NavegacionTests.cs`; referencias de framework en `GastosPersonales.TESTS.csproj` |
| Documentación modificada | README, CHANGELOG y secciones de los documentos 01 a 07 |
| Documentación nueva | [Guía de acceso](08-GuiaDeAcceso.md) y este informe |
| Eliminaciones de esta intervención | Ninguna. Las bajas de Form1.cs, Form1.Designer.cs y Form1.resx proceden del trabajo local previo. |

## Decisiones que conviene estudiar

- **Límites entre capas.** Los formularios delegan en CORE. DATA implementa la persistencia parametrizada. Principal recibe una sesión con identidad pública. El cierre de sesión y las transiciones pertenecen al contexto.
- **Contraseñas.** Hash, salt e iteraciones se construyen juntos y quedan de solo lectura. La creación usa PBKDF2-HMAC-SHA256, salt aleatorio de 16 bytes, derivado de 32 bytes y 600 000 iteraciones. La lectura comprueba longitudes Base64 antes de decodificar y conserva el intervalo aceptado de 600 000 a 2 000 000. No se añadió compatibilidad histórica hipotética.
- **Datos incompatibles.** El repositorio lee el coste como entero de 64 bits y verifica el rango antes de convertir. Una fecha incompatible tiene tratamiento de error técnico. CORE rechaza nombres con controles, pares sustitutos mal formados o menos de tres puntos de código. Mantiene el límite de 50 unidades UTF-16 de la interfaz.
- **Concurrencia.** El bloqueo de reenvíos evita clics o Enter simultáneos en la misma ventana. La garantía de usuario único entre procesos reside en la clave primaria SQLite. El conflicto dirigido a esa clave preserva la fila ganadora.
- **Alcance de la protección.** La autenticación protege el flujo de la interfaz. SQLite y las copias siguen siendo legibles con los permisos adecuados del sistema operativo.

## Verificación y evidencias

Los cuatro proyectos compilaron en las cuatro configuraciones con MSBuild de Visual Studio 2026, sin errores ni advertencias de código propio. Se ejecutó la batería completa en cada configuración. Se cotejaron los nombres de las 76 pruebas originales contra las aprobadas en cada TRX.

| Configuración | Originales | Nuevas | Fallidas | Omitidas | Evidencia local |
|---|---:|---:|---:|---:|---|
| Debug x86 | 76/76 | 4/4 | 0 | 0 | `verificado-dia2-Debug-x86.trx` |
| Debug x64 | 76/76 | 4/4 | 0 | 0 | `verificado-dia2-Debug-x64.trx` |
| Release x86 | 76/76 | 4/4 | 0 | 0 | `verificado-dia2-Release-x86.trx` |
| Release x64 | 76/76 | 4/4 | 0 | 0 | `verificado-dia2-Release-x64.trx` |

El diagnóstico del ejecutable detectó SQLite 3.46.1, esquema 2 y claves foráneas activas en los cuatro procesos. Las pruebas adicionales cubren el ciclo real con reapertura y cierre confirmado, la denegación de acceso a Principal sin sesión, los límites Unicode del nombre y una fecha de creación incompatible. El recorrido STA usa una base temporal propia, pulsa los controles y comprueba también la eliminación de la contraseña después del rechazo.

### Incidencia de temporización

Dos intentos previos de x86 terminaron con 79 de 80 pruebas aprobadas al alcanzar el límite global de 60 segundos del recorrido STA. Se conservaron ambos resultados.

- Debug x86 alcanzó el límite en el paso 6 (`cierre-dia2-Debug-x86.trx`).
- Release x86 alcanzó el límite en el paso 2 (`cierre-dia2-final-Release-x86.trx`).

En la prueba se añadieron tiempos de transición y el estado de la ventana para el diagnóstico. Se mantuvieron las aserciones, el número de casos y el plazo. El ensayo aislado (`diagnostico-navegacion-release-x86.trx`) completó el recorrido en unos 45 segundos. La matriz final aprobó con la instrumentación. La causa última de la variación temporal no está demostrada. Si se repite, conviene revisar la transición registrada antes de atribuirla al almacenamiento o a la autenticación.

Los nombres identifican evidencias locales de `TestResults` excluidas de Git. El [procedimiento de pruebas](15-ManualDeInstalacion.md#compilar-y-ejecutar-las-pruebas) genera un nombre distinto en cada ejecución para conservar los resultados anteriores.

## Diseño y usabilidad

Se conservan los iconos integrados en el proyecto, los textos de registro y la paleta. El botón de acción recibe Enter, Tab recorre los campos y el área de respuesta queda separada de FINANCE. El menú presenta ocho opciones futuras con texto #94A3B8 sobre #1E293B. La verificación en ejecución confirmó que están habilitadas y usan esos colores. La relación de luminancia calculada es 5,71:1 en estado normal.

En la etapa visual se midieron los tamaños de cliente a 96 DPI: 520 × 530, 520 × 470 y 1280 × 800. También se ejercitaron factores geométricos de 1,25 y 1,50 sin solapamientos entre hermanos ni controles fuera de sus contenedores. Son simulaciones de geometría; la legibilidad con escalado nativo de Windows a 120 y 144 DPI sigue pendiente. Visual Studio 2026 confirmó la apertura de las tres vistas de diseño y su documento activo. La inspección geométrica se hizo en ejecución.

## Checklist de las 16 etapas

| Etapa | Resultado |
|---:|---|
| 1 | Instrucciones y alcance excepcional revisados |
| 2 | Cuatro proyectos .NET Framework 4.8 y dependencias existentes conservados |
| 3 | Estado inicial, código local y evidencia histórica contrastados |
| 4 | Recorrido integral de acceso implementado |
| 5 | Registro con validación, confirmación, teclado y limpieza de campos |
| 6 | Acceso con rechazo genérico y espera temporal |
| 7 | Principal protegido, estados vacíos y cierre confirmado |
| 8 | Inicialización y navegación bajo un solo bucle de mensajes |
| 9 | Credenciales, Unicode, iteraciones, UTC y sesión revisados |
| 10 | Iconos, recursos, contraste y distribución comprobados con el alcance descrito |
| 11 | Batería original conservada y cuatro casos adicionales |
| 12 | Matriz de compilaciones y ejecuciones detallada en la tabla de resultados |
| 13 | README, CHANGELOG, documentación técnica, manual e informe actualizados |
| 14 | Rama e índice revisados; evidencias de prueba excluidas de Git |
| 15 | Pruebas con bases temporales; esquema y AGENTS.md conservados |
| 16 | Inventario, resultados, limitaciones y pendientes entregados para revisión |

## Control de versiones y siguientes pasos

Cierre técnico completado. Rama local `master`, HEAD `4961aa81845e14877b00d1fa4aac193799e41ce8`. Índice vacío. La revisión por rutas de los candidatos y las comprobaciones de exclusión no identificaron bases, respaldos, credenciales por nombre, binarios ni TRX para publicar. Las pruebas contienen valores sintéticos. El alcance de esta comprobación no equivale a auditar todos los secretos del equipo. El historial y los cambios manuales anteriores se conservaron.

Para el día 3, comenzar por reglas y pruebas para apertura de cuentas y movimientos en céntimos, con control de sesión y escrituras transaccionales. El cierre administrativo queda pendiente de autorización. Mensaje de commit propuesto:

`Implementación de la autenticación, interfaces gráficas y pruebas del día 2`
