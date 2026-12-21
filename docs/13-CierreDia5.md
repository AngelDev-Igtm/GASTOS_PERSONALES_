# FINANCE · Cierre administrativo del día 5

## Aceptación funcional del 20 de diciembre de 2026

El propietario confirmó la aprobación de las pruebas manuales de aceptación y de las regresiones del Dashboard. Quedan aceptados BUG-003 a BUG-006 (DAS-03 a DAS-06) en AceptacionDia5-03. La primera ronda registró 159 de 163 grupos y 14 de 15 etapas. La confirmación final es cualitativa. Se conservan las cifras iniciales sin inferir un nuevo recuento.

Se cotejaron los nombres y resultados en los cuatro TRX de la [matriz definitiva](14-PruebasFinales.md). Cada uno contiene los mismos 190 casos distintos aprobados. Son 760 ejecuciones sin fallos ni omisiones. El cierre administrativo verificó las evidencias existentes sin repetir las pruebas. Se conservan 126 TRX locales, incluidos pilotos, fallos e interrupciones, fuera de Git.

| Evidencia local en TestResults | SHA-256 |
|---|---|
| das-final2-Debug-x64.trx | A84D95B0868EB5D9850A645326074A1C429C6EF647F1118A520DE89C9E170C0D |
| das-final2-Debug-x86.trx | 0428F77A1ED6083F81F280B7B06F0ACA323226C5C1B564B0BEBD8E498F652F0A |
| das-final2-Release-x64.trx | E7C8485137744E65F13E60036090248C93E95862ECDB11F5B89F187FA88D1F82 |
| das-final2-Release-x86.trx | 3AF9DC94BDFAE1E9EEB0E744588871F89B892F91FBB5B330A4B07455FD7D8C43 |

## Riesgos que permanecen abiertos

- La base y las copias contienen datos en claro. DPAPI protege el comprobante local. Siguen pendientes la auditoría especializada, la revisión del proveedor SQLite y una decisión independiente sobre cifrado y gestión de claves.
- La recuperación de emergencia depende del perfil de Windows y de la última copia acreditada. Quedan por ensayar fallos de disco, pérdida de comprobante, espacio insuficiente y recuperación en otro equipo.
- Medir el coste de reconstruir Inicio tras cada escritura con grandes volúmenes y comprobar la instalación en equipos de destino. Se mantienen documentados los incidentes de compilación y los límites de reproducción.
- El cierre autoriza el registro privado en master. La distribución, las etiquetas y las publicaciones oficiales requieren una decisión independiente.

## Antecedentes de la intervención

Las siguientes secciones documentan etapas anteriores. Las referencias históricas a aceptación pendiente quedan sustituidas por la confirmación anterior.

**19 de diciembre de 2026 · Candidata privada, pendiente de aceptación.** La intervención partió de master en `44bf3de973a8af23c8dea0e638d3f7928f842ffe`, sin cambios locales visibles. El alcance aprobado cubre V5 y pruebas exclusivamente sintéticas. La aceptación, el registro en Git y la distribución son decisiones separadas del propietario.

## Incidencias y resultados observables

| Caso | Hallazgo | Intervención y evidencia |
|---|---|---|
| INC-001 | En Finanzas se validaba el objeto y se preguntaba antes de consultar el saldo en DATA. Planificación también confirmaba antes de la escritura. | El ensayo transaccional revierte los cambios antes de preguntar y el guardado vuelve a validar. Se ensayaron gasto, transferencia, servicio y abono. La prueba gráfica vigila si se abre un diálogo al editar por encima del saldo. |
| INC-002 | La acción disponible para operaciones era Anular. Las FK de auditoría y los triggers V4 impedían el borrado directo. | V5 separa identidades, reserva los ID y audita la baja con motivo. Se ofrece Eliminar junto a Anular. Se mantienen las reglas de los catálogos y las bajas auditadas de presupuestos y servicios. |
| INC-003 | El flujo anterior no ofrecía la eliminación solicitada. No se reprodujo una fórmula errónea de saldo ni se examinó la instalación del propietario. | Con apertura de S/ 500 y gasto de S/ 100 se observaron S/ 400. Cancelar conservó S/ 400. La baja dejó S/ 500 y cero filas operativas de ese gasto. Repetir la baja se rechazó. Se comprobó reapertura y concordancia con el informe. |
| INC-004 | El detalle mezclaba nombres de columnas, booleanos, versiones e imágenes JSON. | Se ocultó la versión de las grillas operativas, se separaron los datos en líneas, se muestran importes en soles y se diferenciaron acciones. Los detalles internos permanecen en la base. Falta la lectura humana de todos los mensajes en las escalas reales. |
| Configuración | El botón mostraba un aviso de módulo pendiente. | Se conectó al contexto autenticado. Se añadieron información de cuenta, cambio de contraseña, visibilidad, copia local, recuperación y datos de versión. El recorrido completo de los selectores de Windows queda pendiente. |
| Recuperación | Faltaba restaurar una copia con verificación y preservar el estado previo. | Se restauraron copias sintéticas V4 y V5 y se indujo una excepción después de copiar páginas. La recuperación se verificó sobre el estado anterior. |

## Decisiones de ingeniería bajo la autorización general

- Se eligió una migración incremental V5. Se conserva V2 como esquema de partida, junto con todas las migraciones anteriores. La [justificación y el modelo](05-BaseDeDatos.md#ampliación-v5) explican las referencias históricas. V5 reserva identificadores y extiende el contador de abonos para impedir que una lectura anterior vuelva a parecer actual después de una eliminación.
- Una eliminación afecta a la operación y conserva información de auditoría. Una anulación puede seguir consultándose en la lista. No se habilitó una purga de datos personales. Se limita la retirada de pagos antiguos cuando no puede reconstruirse el calendario. Eliminar una cuota exige procesar también su efecto financiero.
- El editor realiza una ejecución reversible antes de pedir permiso. Reutiliza las validaciones existentes a costa de dos recorridos. Un conflicto posterior todavía puede impedir el guardado. La interfaz refresca el módulo al guardar e Inicio al regresar. No hay actualización en vivo entre ventanas de procesos distintos.
- Las copias manuales exigen archivos nuevos en un disco local fijo y los permisos de la cuenta Windows. El límite de entrada de 2 GiB es operativo. Se verifica la contraseña del respaldo y se mantiene la de la instalación. El cierre de sesión se aplica al proceso actual. No se añadió cifrado ni se instalaron paquetes.
- Se usaron cuatro trabajadores MSTest por ejecución y dos combinaciones a la vez, con distinta configuración y arquitectura. Se mantienen los hilos dedicados y los límites originales de concurrencia. No se cambian los tiempos de espera para acomodar fallos.
- La carpeta portátil se preparó en el árbol ignorado de compilación. Los diagnósticos sintéticos fueron procesos independientes iniciados por línea de comandos. No se certifica una instalación limpia en otro equipo.

## Estado y límites de la evidencia

La [matriz de compilación y pruebas](14-PruebasFinales.md) detalla los resultados por configuración, los errores intermedios, la conservación de 163 casos y las mediciones. El [manual de instalación y respaldo](15-ManualDeInstalacion.md) identifica las dos compilaciones y el riesgo de abrir el perfil normal.

| Prioridad para decidir la aceptación | Pendiente |
|---|---|
| Alta | Evaluar la confidencialidad del almacenamiento sin cifrar, las ACL del destino, bibliotecas nativas y la procedencia de cualquier respaldo antes de utilizar información real. |
| Alta | Ensayar en perfil desechable la restauración con poco espacio, permisos denegados, indisponibilidad de la copia preventiva y cierre abrupto en distintas fases. La recuperación previa al acceso está limitada al último respaldo manual acreditado. |
| Alta | Confirmar reglas de eliminación, históricos heredados, saldos y cierres con el propietario. Comprobar manualmente el rechazo de otra instancia del mismo perfil durante la restauración. |
| Media | Revisión manual del diseñador, teclado, contraste, navegación y DPI en Windows. Probar en otro equipo la carpeta local y dependencias. No hay instalador ni firma de distribución. |
| Media | Medir latencias repetidas y crecimiento de memoria, consultas y auditorías a largo plazo. La lectura de historiales completos puede bloquear la ventana. Evaluar paginación y consultas específicas si el propietario lo prioriza. |

## Lista de aceptación del propietario

Usar solo un perfil limpio de prueba. Registrar para cada paso la arquitectura, la escala, la acción, el resultado esperado y el observado. Lista histórica para reproducir la revisión. La aceptación global consta al principio del informe. No se dispone de un acta individual por casilla.

- Instalación. Contrastar el hash del ejecutable y los seis archivos. Ejecutar el diagnóstico y abrir el programa solo en el perfil aislado. Repetir en x86 y x64.
- Registro. Verificar logo, orden con Tab, límites del nombre, claves distintas, mostrar y ocultar, registrar con Enter y comprobar que no aparece una segunda alta.
- Acceso. Probar una clave incorrecta, esperar el reintento, mostrar y ocultar, iniciar sesión y confirmar que las claves no permanecen al cerrar sesión. Cancelar y confirmar el cierre.
- Inicio. Revisar tarjetas y las ocho pestañas de actividad, presupuestos, servicios, vencimientos, ingresos y gastos, balance mensual, gastos del mes y uso de límites. Pulsar Inicio tras cada operación.
- Cuentas. Registrar con S/ 500, Editar, Guardar cambios, Nuevo, Cancelar, Ver detalles y Ver historial. Intentar Desactivar y Eliminar con fondos. Con una cuenta vacía probar Desactivar, Reactivar y Eliminar.
- Categorías. Probar entrada, salida, duplicado, edición, rechazo por dependencias, desactivación, reactivación y eliminación de una categoría libre. Comprobar historial y filtros.
- Métodos de pago. Registrar, renombrar, desactivar y reactivar. Confirmar el rótulo original en una operación anterior y eliminar un método libre.
- Movimientos. Comprobar el ejemplo 500 → 400 → 500. Ensayar sobregiro, edición de importe y cuenta, ingreso consumido, motivo obligatorio, Cancelar, Anular y Eliminar. Comprobar que una anulación ya aplicada no duplica la devolución.
- Transferencias. Probar misma cuenta, saldo exacto e insuficiente. Rectificar origen, destino e importe. Anular y eliminar. Comprobar las dos cuentas y el total.
- En cada listado financiero comprobar Buscar, filtros por estado, tipo y fechas disponibles, Actualizar listado, Limpiar filtros, Ver detalles y Ver historial. Probar una selección vacía y cancelar las confirmaciones.
- Presupuestos. Usar Nuevo, Guardar, Volver, Editar, Ver detalles, Historial y Eliminar. Buscar por año y mes, probar 2026-1, combinar categoría y texto, actualizar y limpiar. Confirmar que desaparecen datos anteriores al invalidar el período.
- Suscripciones. Crear, editar precio, pausar, reactivar y cancelar el servicio. Registrar pago, revisar Pagos, rectificar, anular, eliminar el último pago y comprobar el vencimiento. Intentar cobro repetido y eliminación con dependencias.
- Préstamos. Probar alta, edición, abono parcial y liquidación. Rectificar, anular y eliminar pagos. Verificar que solo intereses y costos forman gasto. Intentar retirar el contrato con pagos y sin ellos.
- Planificación. Repetir Buscar, Limpiar filtros, Actualizar, Ver detalles, Historial, Guardar y Volver en cada formulario aplicable. Verificar motivos y efecto de cerrar el editor con Escape.
- Reportes. Recorrer Ingresos y gastos, Gastos por categoría, Ingresos por categoría, Movimientos por cuenta, Transferencias, Presupuestos, Suscripciones, Pagos de servicios, Préstamos y deuda y Pagos de préstamos. Probar Mes de inicio, filtros, Actualizar, Limpiar filtros y desplazamiento. Conciliar con Inicio.
- Configuración. Verificar titular y versiones, mostrar y ocultar campos, clave actual incorrecta, confirmación desigual y cambio correcto. Entrar de nuevo. Crear respaldo, cancelar los selectores, probar un nombre existente y restaurar una copia sintética con contraseña anterior. Revisar la preventiva y pulsar Cerrar.
- Revisar todos los formularios al 100 %, 125 % y 150 % reales, tamaño mínimo, foco, lectura de avisos, contraste, iconos y acceso al diseñador de Visual Studio 2026 donde corresponda. Los módulos construidos en ejecución requieren inspección al abrirlos.
- Reiniciar, comprobar saldos e informes y registrar por separado defectos, propuestas de mejora y decisión de aceptación.

## Retrospectiva

La planificación inicial midió avances por día antes de precisar lo que debía significar retirar un registro. El esquema de historial quedó acoplado a las filas activas. La diferencia entre anular y eliminar obligó a revisar formularios, claves foráneas, pruebas y documentación. Otro requisito desarrollado tarde fue recuperar una copia integral sin volver a una contraseña obsoleta.

La validación transaccional protegía los datos, pero el orden de la confirmación dejaba al usuario decidir sobre una operación inviable. Las pruebas centradas en repositorios no medían esa interacción. El primer piloto de V5 mostró además que cambiar el orden de vista y tabla afecta a otros triggers. Estas dependencias explican trabajo adicional. No hay un registro de horas que permita atribuir porcentajes del retraso.

Para próximos ciclos conviene acordar ejemplos de aceptación por módulo antes de diseñar las FK, ensayar la restauración desde la primera migración, mantener escenarios de fallo y medir la respuesta de la interfaz además del SQL. Los cambios de alcance deben registrarse junto con costo, riesgo y criterios de salida. La cantidad de casos aprobados no resuelve la evaluación de usabilidad, privacidad ni recuperabilidad.

## Inventario de la intervención

53 rutas de fuente y documentación. Los binarios y TRX son artefactos locales ignorados.

| Estado | Ruta |
|---|---|
| Modificado | `AGENTS.md` |
| Modificado | `CHANGELOG.md` |
| Nuevo | `database/migration_004_to_005.sql` |
| Modificado | `docs/02-Requerimientos.md` |
| Modificado | `docs/03-ReglasDeNegocio.md` |
| Modificado | `docs/04-Arquitectura.md` |
| Modificado | `docs/05-BaseDeDatos.md` |
| Modificado | `docs/06-DiccionarioDeDatos.md` |
| Modificado | `docs/07-Pruebas.md` |
| Modificado | `docs/08-GuiaDeAcceso.md` |
| Nuevo | `docs/13-CierreDia5.md` |
| Nuevo | `docs/14-PruebasFinales.md` |
| Nuevo | `docs/15-ManualDeInstalacion.md` |
| Modificado | `GASTOS PERSONALES/ContextoAplicacion.cs` |
| Modificado | `GASTOS PERSONALES/Forms/EditorPlan.cs` |
| Modificado | `GASTOS PERSONALES/Forms/EstiloPlan.cs` |
| Nuevo | `GASTOS PERSONALES/Forms/FrmConfiguracion.cs` |
| Modificado | `GASTOS PERSONALES/Forms/FrmFinanzas.cs` |
| Modificado | `GASTOS PERSONALES/Forms/FrmPlan.cs` |
| Modificado | `GASTOS PERSONALES/Forms/FrmPrincipal.cs` |
| Modificado | `GASTOS PERSONALES/Forms/FrmReportes.cs` |
| Modificado | `GASTOS PERSONALES/GASTOS PERSONALES.csproj` |
| Modificado | `GASTOS PERSONALES/Program.cs` |
| Modificado | `GastosPersonales.CORE/Interfaces/IMovimientoRepository.cs` |
| Modificado | `GastosPersonales.CORE/Interfaces/IPlanRepository.cs` |
| Modificado | `GastosPersonales.CORE/Interfaces/ITransferenciaRepository.cs` |
| Modificado | `GastosPersonales.CORE/Interfaces/IUsuarioRepository.cs` |
| Modificado | `GastosPersonales.CORE/Services/AutenticacionService.cs` |
| Modificado | `GastosPersonales.CORE/Services/MovimientoService.cs` |
| Modificado | `GastosPersonales.CORE/Services/PlanService.cs` |
| Modificado | `GastosPersonales.CORE/Services/TransferenciaService.cs` |
| Modificado | `GastosPersonales.DATA/Database/InicializadorBaseDatos.cs` |
| Nuevo | `GastosPersonales.DATA/Database/RespaldoSQLite.cs` |
| Modificado | `GastosPersonales.DATA/GastosPersonales.DATA.csproj` |
| Nuevo | `GastosPersonales.DATA/Repositories/BajasFinancieras.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/ConsultasPlan.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/ControlCatalogo.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/MovimientoRepository.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/PagosPlan.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/PlanRepository.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/RectificacionFinanciera.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/TransferenciaRepository.cs` |
| Modificado | `GastosPersonales.DATA/Repositories/UsuarioRepository.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/ConexionSQLiteTests.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/CrudFinancieroTests.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/Dia4Tests.cs` |
| Nuevo | `GastosPersonales.TESTS/IntegrationTests/FinanzasDia5Tests.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/InicializadorBaseDatosTests.cs` |
| Nuevo | `GastosPersonales.TESTS/IntegrationTests/InterfazDia5Tests.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/MigracionDia4Tests.cs` |
| Modificado | `GastosPersonales.TESTS/IntegrationTests/MigracionV3Tests.cs` |
| Nuevo | `GastosPersonales.TESTS/IntegrationTests/RecuperacionDia5Tests.cs` |
| Modificado | `README.md` |

## ERROR-06 · Configuración ausente del proyecto de Visual Studio

**Resuelto el 19 de diciembre de 2026.** Se reprodujo CS0246 en ContextoAplicacion.cs(73,47) al reconstruir la solución con MSBuild, Debug y Any CPU en directorios de salida e intermedios nuevos. El Explorador del proyecto abierto tampoco enumeraba el formulario. Existía el archivo físico con la clase interna sellada `GASTOS_PERSONALES.Forms.FrmConfiguracion : Form` y el constructor `FrmConfiguracion(AutenticacionService acceso, InicializadorBaseDatos inicializador)`. Ambos argumentos y el espacio de nombres eran correctos. Faltaba la inclusión explícita en el proyecto WinForms clásico.

### Discrepancia con las pruebas anteriores

La huella encontrada antes de corregir fue `64C1DD087C0A67479BDA0AA51555DD70A26CD4F8E07EF938DB4557D5FF94305A`. Sustituir únicamente en memoria el proyecto WinForms por la versión de HEAD más la entrada Compile del formulario después de FrmPlan reprodujo exactamente la [huella de la matriz anterior](14-PruebasFinales.md). El archivo observado se había guardado a la 01:03:10, después de aquella matriz. La evidencia identifica la diferencia y no permite atribuirla a una persona o mecanismo de guardado. El diagnóstico anterior acreditaba una compilación por línea de comandos. Faltaba validar la solución abierta en el IDE.

### Corrección y verificación

- Se agregó el archivo existente mediante el sistema de proyectos de la instancia abierta de Visual Studio 2026. Se guardó el .csproj y se conservó el formato de los otros formularios. Se evitó descargar el proyecto o descartar cambios externos. El Explorador devolvió y seleccionó el nodo `GASTOS PERSONALES / GASTOS PERSONALES / Forms / FrmConfiguracion.cs` mediante la jerarquía del IDE. Se comprobó BuildAction Compile. No se alteraron el formulario, ContextoAplicacion ni las reglas de negocio.
- La solución asigna Debug y Release a Any CPU en los cuatro proyectos. x86 y x64 se generan mediante PlatformTarget. No hay plataformas independientes de solución con esos nombres. No se cambiaron los mapeos.
- Se reconstruyeron los cuatro proyectos en seis combinaciones de Debug y Release con AnyCPU, x86 y x64, con directorios nuevos por combinación. Las pruebas usaron copias verificadas por SHA-256 de los binarios recién compilados. Una invocación preliminar de VSTest rechazó el argumento de plataforma antes de ejecutar casos. Se corrigió la invocación usando dotnet test y RunConfiguration.TargetPlatform.
- En `GastosPersonales.TESTS/IntegrationTests/NavegacionTests.cs` se añadió `Error06ConfiguracionDesdeMenuAutenticado`. El flujo usa EntornoSQLite y atraviesa Registro, Login, FrmPrincipal y el botón opcionConfiguracion. Comprueba la ventana modal visible, propietario, campo protegido, cuatro acciones visibles y regreso al acceso tras cerrar sesión. Se mantuvo la prueba de visibilidad y escalado de Configuración.
- La revisión de elementos evaluados por MSBuild confirmó RespaldoSQLite y BajasFinancieras en DATA, la migración V5 como recurso en DATA y contenido de TESTS, y los tres archivos de pruebas del día 5. Los documentos 13 a 15 permanecen en docs. Las diez altas del día 5 siguen sin seguimiento de Git. Deben incluirse al versionar con autorización.
- El inventario anterior de 53 rutas corresponde a la entrega original. Esta regresión añade la modificación de NavegacionTests.cs y deja 54 rutas pendientes.

| Evidencia local en TestResults | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|
| error06-14e8d1ec-Debug-x86.trx | 2 | 0 | 0 |
| error06-14e8d1ec-Debug-x64.trx | 2 | 0 | 0 |
| error06-14e8d1ec-Release-x86.trx | 2 | 0 | 0 |
| error06-14e8d1ec-Release-x64.trx | 2 | 0 | 0 |

Huella de las seis compilaciones y cuatro TRX de esta intervención — `CB0B32D107842964BDAB95B298B4578EFE5485F8AA1A893B407C9DA710E29735`. Después el IDE persistió el metadato `SubType=Form` en la entrada Compile de las líneas 61 a 63. Se comprobó que retirar solo ese metadato en memoria recupera la huella anterior. Con el proyecto definitivo, huella `8CF935B7A9BFA3F371C429AE6DA5954295FD3C380AEFA2E58EF50C8108755647`, se ejecutaron Clean y Build en Visual Studio 2026 Debug Any CPU. Ambos devolvieron cero proyectos con error. El proyecto quedó guardado.

Se conservan 103 TRX locales. La verificación de ERROR-06 comprende ocho ejecuciones dirigidas. No se repitió la batería completa ni se sustituyeron las carpetas de la candidata. La comprobación de la jerarquía se realizó mediante el modelo de Visual Studio, sin captura de pantalla ni validación manual del diseñador.

## Estabilización funcional · 19 de diciembre de 2026

La candidata anterior fue AceptacionDia5-02. Las cifras y rutas anteriores son históricas. Se añadieron el perfil de ensayo y la reserva de instancia en Program, ConexionSQLite y RespaldoSQLite, la recuperación previa al acceso en ContextoAplicacion, avisos y carpeta de ensayo en FrmConfiguracion, la protección ante ausencia de base en InicializadorBaseDatos y la revocación del comprobante en UsuarioRepository. RecuperacionDia5Tests incorpora cinco regresiones. Se mantienen la arquitectura, SQLite V5 y las dependencias.

MSBuild evaluó 18 archivos Compile en presentación, 34 en CORE, 16 en DATA y 28 en TESTS. Sin fuentes C# ni recursos resx excluidos detectados. CORE es independiente, DATA usa CORE y presentación y TESTS referencian ambas capas. El evento ModuloPendiente_Click delega en la navegación activa. movimientos_Paint está vacío y no ejecuta operaciones financieras.

La matriz y los diagnósticos se detallan en [Pruebas finales](14-PruebasFinales.md). No se reprodujo un defecto financiero adicional. Quedan pendientes los selectores de archivo, la interacción completa con el diálogo de emergencia, todas las combinaciones de botones y escalas, fallos de disco, la auditoría especializada de seguridad y la aceptación. No se certifica la sincronización de cada pestaña abierta del IDE. El control automático rechazó una recarga por posible sobrescritura. Se recompiló la solución desde disco. Sin publicación ni registro en Git.

## Revisión del Dashboard · 20 de diciembre de 2026

El propietario informó 159 de 163 grupos manuales aprobados y 14 de 15 etapas. BUG-003, BUG-004, BUG-005 y BUG-006 se refieren al saldo, ingresos, gastos y bajas. El propietario confirmó posteriormente la aprobación de las regresiones en AceptacionDia5-03.

Antes de la corrección, la prueba con ventanas reales confirmó diez discrepancias mientras Movimientos permanecía abierto. La cuenta pasó de 0 a 500, luego a 400 y volvió a 500 al eliminar el gasto. Las etiquetas se mantuvieron en cero. El refresco de ContextoAplicacion se producía en finally al terminar ShowDialog. FrmFinanzas solo recargaba su propia lista. En los tres ciclos que cerraron cada módulo antes de leer Inicio, las cifras ya coincidían. No se reprodujo la persistencia tras volver que observó el propietario. No se atribuye a la base, caché o fechas sin evidencia.

FrmFinanzas y FrmPlan emiten CambioConfirmado después de guardar. La ventana secundaria de pagos recibe el mismo delegado. ContextoAplicacion conecta estos avisos a ActualizarInicio. Dashboard.cs fuerza el repintado de las tarjetas tras actualizar su contenido. Continúan el refresco al cerrar, al mostrar la ventana y al pulsar Inicio. No se cambian formularios de diseño, CORE, DATA, SQLite ni las reglas de baja.

CuentaRepository y ConsultasPlan leen VW_SaldoCuenta, que considera los saldos iniciales, operaciones vigentes y ambos extremos de las transferencias. El saldo es global. InformeFinanciero.CalcularFlujo solo suma ingresos y gastos vigentes del intervalo. Inicio emplea el mes local actual y Reportes debe compararse con el mismo período. El valor transferido entre cuentas propias no modifica el total.

Repetir los cuatro casos con el perfil de ensayo. Si persiste el fallo, registrar arquitectura, fecha ficticia, período, valores antes y después, si el módulo seguía abierto y resultado al pulsar Inicio. Queda por cuantificar el rendimiento de los pagos secundarios mediante la medición del coste de reconstruir Inicio en cada escritura y la auditoría de seguridad. Las bases y copias continúan en claro.
