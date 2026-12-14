# FINANCE · Cierre administrativo y auditoría extraordinaria del día 4

**13 de diciembre de 2026 · Cierre administrativo en master.** El propietario autorizó registrar el trabajo del día 4, incluida la corrección FIL-01. FINANCE continúa en desarrollo. La aceptación del producto, la publicación y el inicio del día 5 siguen pendientes de decisiones independientes.

## Alcance y punto de partida

El trabajo parte de `master` en `b64cde4d5679d41b27a8336d029feb347461dd9d`. Se conservaron los cambios locales previos en FrmPrincipal y los archivos del diseñador. La referencia del día 3 era SQLite V3, con 15 tablas STRICT, 11 índices explícitos, 46 triggers, 5 vistas, 35 filas de referencia y 121 casos por configuración.

Se revisaron las instrucciones del proyecto, los cierres históricos, la solución, las migraciones, la sesión, la navegación, las reglas de catálogos, la escritura financiera, las vistas y las pruebas sintéticas. V3 no representaba una anulación de deuda o abonos con conservación de sus componentes ni permitía liberar el período de un servicio manteniendo su historial activo y anulado. El desarrollador autorizó expresamente la extensión incremental V4 para ese alcance. Las pruebas no requieren el archivo personal.

## Matriz CRUD

| Entidad | Alta | Lectura | Edición o rectificación | Retiro |
|---|---|---|---|---|
| Presupuesto | Límite mensual positivo | ID, categoría, período, consumo y estado | Límite y período con versión y motivo | Borrado auditado, sin borrar gastos |
| Suscripción | Nombre, categoría, precio opcional, frecuencia, vencimiento | ID, nombre, estado y próximos servicios | Nombre, precio y frecuencia. Calendario sin pagos vigentes o corrección de una fecha heredada ausente o ya cubierta. Pausa y reactivación | Cancelación final o eliminación sin historial de pagos |
| Pago de servicio | Movimiento, registro permanente, enlace activo y avance de vencimiento | Historial por contrato y período | Revisión del gasto y del vínculo en una transacción | Anulación del último vencimiento acreditado. Se libera el período y se conserva el gasto anulado |
| Préstamo recibido | Desembolso, componentes, cuotas y vencimiento opcional | ID, entidad, estado y deuda desglosada | Datos descriptivos. Cambios financieros solo sin historial y con saldos válidos | Anulación sin pagos vigentes y con solvencia histórica |
| Pago de préstamo | Abono por componente, fecha, cuenta y método | Historial del préstamo | Versión, motivo y recálculo de deuda y saldos | Anulación con reversión del efecto, sin borrado físico |
| Inicio y reportes | No aplica | Resumen actualizado, gráficos y diez consultas | Filtros en memoria sobre una lectura consistente | No aplica |

## Resultados funcionales

### Presupuestos

El consumo incluye únicamente gastos vigentes de la categoría y el mes. Una rectificación cambia el agregado, una anulación lo retira. Los estados son Normal, Advertencia desde el 80 %, Agotado al 100 % y Excedido por encima. Se admite un disponible negativo y se alerta sin bloquear un gasto cubierto por la cuenta.

### Suscripciones

Los vencimientos mensuales, trimestrales y anuales conservan el día de referencia al atravesar un mes corto. El programa solo cobra por acción del titular. El nuevo importe de referencia no altera los pagos previos. Un pago ordinario requiere servicio activo y período pendiente. Movimientos sigue rechazando modificaciones directas de gastos vinculados.

### Préstamos

El saldo incorpora el desembolso y descuenta los pagos. La deuda distingue capital, intereses y costos. El resultado del período solo incluye intereses y costos pagados. En el ejemplo automatizado, S/ 100 iniciales más S/ 1 000 de capital dejan S/ 1 100 en caja y S/ 1 100 de deuda por los S/ 100 de interés pactado. El abono de S/ 200 más S/ 20 deja S/ 880 en caja y S/ 880 de deuda, con S/ 0 de ingreso y S/ 20 de gasto. Se verifican igualmente la corrección y las anulaciones.

### Inicio y reportes

Las cuatro tarjetas reúnen saldos totales, fondos activos e inactivos, ingresos, gastos, balance, deuda y posición neta. Se muestran las últimas 20 partidas vigentes, presupuestos del mes, servicios activos con vencimiento y préstamos pendientes con fecha. Los gráficos representan ingresos y gastos de seis meses, balance de cada mes, distribución del gasto mensual y consumo de límites. La serie de balance representa flujos mensuales, sin estimar saldos históricos de cierre.

Reportes permite consultar ingresos y gastos, gastos por categoría, ingresos por categoría, actividad por cuenta, transferencias, presupuestos, suscripciones, pagos de servicios, préstamos y pagos de préstamos. Los filtros dependen del reporte. Las transferencias coinciden por origen o destino una sola vez. Los costos financieros sin categoría se distinguen en la presentación. El informe de deuda usa el saldo pendiente actual de los préstamos desembolsados en el intervalo.

## Integridad, migración y concurrencia

- SQLite V4 conserva 35 filas iniciales y deja 17 tablas STRICT, 12 índices explícitos, 65 triggers y 5 vistas. La instalación nueva aplica la base V2 y las dos ampliaciones. Se conservan intactos los scripts históricos y la semilla.
- El inicializador valida cada origen, mantiene el bloqueo durante la actualización de un archivo existente y comprueba los respaldos de las versiones intermedias. Antes de confirmar V4 coteja el catálogo, la integridad, las FK, los saldos, las deudas y los pagos vinculados. Se demostró la reversión y el reintento sobre V3 temporal.
- RegistroServicio conserva la identidad aunque se anule el cobro. El índice único parcial protege cada período vigente y la referencia diferida obliga a reponer el enlace activo al confirmar. RevisionPlan protege las instantáneas de cambios y sus motivos. La rectificación del movimiento conserva además AuditoriaFinanciera.
- Se preservaron los controles de V3. Los triggers de inserción y actualización de PagoPrestamo se reconstruyeron en la migración para mantener los topes por componente excluyendo abonos anulados y para impedir pagos sobre préstamos anulados.
- PlanService exige sesión, PlanValidator revisa el dato y PlanRepository parametriza valores. La transacción serializable abarca todos los registros relacionados. Se exige la versión al actualizar y se reconstruyen los saldos por fecha y OrdenFinanciero. Una obligación prevista no se registra como gasto.
- Las pruebas con dos escritores comprueban que solo se aplica un pago al competir por el mismo período o por el capital pendiente completo o por un abono parcial desde la misma lectura. Los escenarios de fallo tardío comprueban la ausencia de escrituras parciales.

## Archivos de la intervención

Las rutas de cada fila son relativas al directorio indicado.

| Directorio | Nuevos | Modificados |
|---|---|---|
| Raíz | — | AGENTS.md, README.md, CHANGELOG.md |
| database | migration_003_to_004.sql | verify.sql |
| GastosPersonales.CORE | Interfaces/IPlanRepository.cs, Models/Planificacion.cs, Models/InformeFinanciero.cs, Services/PlanService.cs, Validators/PlanValidator.cs | GastosPersonales.CORE.csproj, Helpers/ConversorMonetario.cs |
| GastosPersonales.DATA | Repositories/PlanRepository.cs, Repositories/PagosPlan.cs, Repositories/ConsultasPlan.cs | GastosPersonales.DATA.csproj, Database/InicializadorBaseDatos.cs, Repositories/MovimientoRepository.cs, Repositories/RectificacionFinanciera.cs |
| GASTOS PERSONALES | Forms/Dashboard.cs, Forms/EstiloPlan.cs, Forms/EditorPlan.cs, Forms/FrmPlan.cs, Forms/FrmReportes.cs | GASTOS PERSONALES.csproj, ContextoAplicacion.cs, Program.cs, Forms/FrmPrincipal.cs, Forms/FrmFinanzas.cs, Forms/FrmPrincipal.Designer.cs y Forms/FrmPrincipal.resx (cambios previos) |
| GastosPersonales.TESTS | UnitTests/CalendarioDia4Tests.cs, IntegrationTests/Dia4Tests.cs, IntegrationTests/MigracionDia4Tests.cs, IntegrationTests/CalidadVisualDia4Tests.cs, IntegrationTests/FiltrosPresupuestoDia4Tests.cs | En IntegrationTests, ConexionSQLiteTests.cs, CrudFinancieroTests.cs, InicializadorBaseDatosTests.cs, MigracionV3Tests.cs, NavegacionTests.cs |
| docs | 12-CierreDia4.md | 01-Analisis.md, 02-Requerimientos.md, 03-ReglasDeNegocio.md, 04-Arquitectura.md, 05-BaseDeDatos.md, 06-DiccionarioDeDatos.md, 07-Pruebas.md, 08-GuiaDeAcceso.md |

Los cambios visuales del propietario en `Forms/FrmPrincipal.Designer.cs` y `Forms/FrmPrincipal.resx` se conservaron. La corrección final en ambos archivos se limitó a los espacios al final de línea. En FrmPrincipal.cs se preservó el manejador local de pintura. La modificación de AGENTS.md se limita a plataforma, inventarios, trayectoria y scripts. CORE sigue siendo independiente de DATA y WinForms.

## Qué se encontró al reanudar

En el árbol local ya estaban los cinco módulos, la migración V4 y las correcciones de esta tabla. Git parte del día 3 y no contiene una instantánea independiente de cada paso intermedio. Se contrastó lo encontrado con los TRX disponibles y con nuevas ejecuciones en entornos temporales.

| Área | Mecanismo hallado en el código | Evidencia y alcance |
|---|---|---|
| Entrada de importes | ConversorMonetario unifica punto y coma decimal en FrmFinanzas y EditorPlan. Comprueba precisión y rango antes de guardar. | Límite de céntimos y editor de presupuestos. Falta recorrer manualmente el resto de campos. |
| Vencimientos heredados | PlanRepository admite un mes posterior cuando solo hay historial heredado y falta la fecha o ya quedó cubierta. | La corrección del editor estaba incompleta para una fecha ya cubierta. Se detalla debajo. |
| Filtros | FrmPlan y FrmReportes descartan la consulta anterior al cambiar criterios. | Día, cuenta de origen y destino, categoría, tipo, limpieza y recuento de diez consultas. Queda pendiente combinar todos los filtros en pantalla. |
| Abonos y precio | Pago captura la versión del contrato. En préstamos se añade la revisión de todos los abonos, incluidos los anulados. | Pago parcial obsoleto, nueva lectura válida, precio anterior conservado y solicitud pendiente invalidada. |
| Deuda fuera de rango | El inicializador y la lectura del informe rechazan un total de deuda que SQLite representa como REAL al desbordar el entero. | Escenarios V3 y V4 sintéticos. El rechazo impide operar con una cifra inexacta. La reparación de datos dañados queda fuera del alcance. |
| Sincronización | Dos tareas de larga duración y barrera de dos participantes. | Una tanda dirigida ya aprobada. Faltaba la verificación tras el cambio en las cuatro configuraciones. |

### Intervenciones de esta reanudación

1. **Rechazo inequívoco.** En [PagosPlan.cs](../GastosPersonales.DATA/Repositories/PagosPlan.cs), CobrarServicio distingue una versión antigua de una suscripción no encontrada. El conflicto de abonos se comprueba por la revisión de los pagos. La excepción de almacenamiento no se acepta como rechazo válido.
2. **Instrumentación.** En [Dia4Tests.cs](../GastosPersonales.TESTS/IntegrationTests/Dia4Tests.cs) se conservan las aserciones financieras y se exige el mensaje específico. Se registran ambos hilos, sus tiempos y la transición de revisión. Los ensayos de volumen comparten la preparación de las operaciones sintéticas.
3. **Fecha heredada.** En [EditorPlan.cs](../GASTOS%20PERSONALES/Forms/EditorPlan.cs), la condición previa bloqueaba cualquier fecha existente con pagos vigentes. Un servicio cuyo vencimiento ya correspondía a un mes pagado quedaba sin vía para atender el aviso de Inicio. El campo ahora sigue RequiereFecha y el último período vigente. La transacción mantiene las restricciones de calendario. El defecto se identificó por inspección del código anterior.
4. **Interfaz.** [CalidadVisualDia4Tests.cs](../GastosPersonales.TESTS/IntegrationTests/CalidadVisualDia4Tests.cs) verifica que se habilita la fecha, se guarda mediante PlanService y se vuelve a proteger sin cambiar el saldo. La medición de Reportes usa el botón real y comprueba que se repinta la tabla y se muestran 10.000 filas. El control previo de compilación indicó MSTEST0037. Se usó Assert.IsGreaterThan manteniendo la exigencia de al menos un repintado.
5. **Documentación.** Se precisaron criterios, arquitectura, manual, resultados de pruebas, informe, estado del proyecto e historial. AGENTS.md conserva las restricciones de seguridad y autorización. En esta reanudación no se modificaron scripts ni se añadió una migración.

### Decisiones técnicas sin aprobación individual

Dentro del alcance autorizado se eligió comprobar el texto íntegro de cada rechazo y la revisión posterior, ejecutar cuatro tandas adicionales de tres carreras por configuración, ampliar dos pruebas existentes de interfaz y medir el repintado forzado de la tabla y sus totales. Estas decisiones aumentan la trazabilidad, aunque cambiar el texto de un aviso obligará a revisar sus pruebas. Se mantuvieron la revisión derivada de pagos, el procesamiento local en memoria y el bloqueo de anulaciones sin fecha acreditada. El propietario conserva la decisión sobre las políticas futuras y los límites de rendimiento aceptables.

## Matriz de verificación

### Auditoría previa a FIL-01

| Configuración | Proyectos | Aprobadas | Fallidas | Omitidas | Nombres del primer cierre | Duración | TRX local |
|---|---:|---:|---:|---:|---:|---:|---|
| Debug x86 | 4 | 157 | 0 | 0 | 146/146 | 213,1 s | `cierre-qa4-20261213-Debug-x86.trx` |
| Debug x64 | 4 | 157 | 0 | 0 | 146/146 | 160,5 s | `qa4-20261213-Debug-x64.trx` |
| Release x86 | 4 | 157 | 0 | 0 | 146/146 | 212,8 s | `qa4-20261213-Release-x86.trx` |
| Release x64 | 4 | 157 | 0 | 0 | 146/146 | 183,0 s | `qa4-20261213-Release-x64.trx` |

**157 casos por configuración y 628 ejecuciones aprobadas antes de FIL-01.** Los cuatro TRX finalizaron con estado Completed. Se conservan los 146 pares de identificador y nombre del primer cierre y se añaden once casos. También se cotejaron los nombres de los 121 casos del día 3. Las compilaciones de esa auditoría con MSBuild de Visual Studio 2026 y el ejecutable de diagnóstico terminaron sin errores ni advertencias. Se examinaron las cabeceras PE y las marcas de arquitectura de los 16 binarios intermedios. No se abrió el diseñador del IDE.

| Configuración | SHA-256 del TRX final |
|---|---|
| Debug x86 | `73A01E802FE3DE134386C62DA6D397636692B76FFEDBC71DB02B675E07A43BA2` |
| Debug x64 | `F675AA2F6AD7ECB1C694DC41E3C1B715F5DABF52F4876E61E92E0FB1F1C5361E` |
| Release x86 | `25267EC07B7FC3F9C4B299FBFB4C20535A0D6F0EDBD001500EE955B52DB23581` |
| Release x64 | `E5A2F865AB3A51D9DB7C617722737427F68F6F3EB4157C1068269E4C2FB2AA6E` |

**Trazabilidad.** Se verificó que las huellas SHA-256 de los 56 TRX anteriores permanecen iguales. Se generaron 29 nuevos, entre controles, baterías, repeticiones y mediciones. Los 85 archivos de esa etapa se mantienen como evidencia histórica. El control Debug x86 compilado antes del ajuste del editor y sus tandas dirigidas se conservaron aparte. Estas cuatro baterías corresponden al editor actualizado antes de corregir el filtro. [Detalle de pruebas, fallos e interrupciones](07-Pruebas.md#auditoría-extraordinaria-del-13-de-diciembre-de-2026).

### Barrera y conflictos

La primera serie de 157 pruebas falló en Debug x86, Release x86 y Release x64 en el caso de suscripción. El tiempo se agotó antes de la escritura. Las evidencias antiguas no identifican qué impidió a los dos participantes reunirse a tiempo. La explicación por saturación del grupo de hilos no está demostrada.

| Configuración | En batería | Repeticiones dirigidas | Rechazos exactos | Llegada máxima | Espera máxima |
|---|---:|---:|---:|---:|---:|
| Debug x86 | 3 | 4 × 3 | 15/15 | 3 ms | 5 ms |
| Debug x64 | 3 | 4 × 3 | 15/15 | 8 ms | 5 ms |
| Release x86 | 3 | 4 × 3 | 15/15 | 40 ms | 6 ms |
| Release x64 | 3 | 4 × 3 | 15/15 | 10 ms | 7 ms |

Se mantuvo el plazo de 20 segundos. La espera máxima medida en las 60 carreras de verificación fue de 7 ms. Se contrastó el rechazo exacto y el avance de revisión de 0 a 1 con las salidas del TRX. En cada carrera participaron dos hilos diferentes fuera del grupo compartido. La muestra incluye las doce carreras de las cuatro baterías y 48 ejecuciones dirigidas adicionales. No se volvió a observar el fallo en esos ensayos.

### Rendimiento

En las cuatro baterías, la lectura tardó de 532 a 909 ms y la respuesta hasta el repintado, de 279 a 393 ms. Al ejecutar solo los dos casos de volumen en Release x64, los intervalos fueron de 37–45 ms y 232–248 ms, respectivamente. Son mediciones independientes de la materialización en memoria y del botón Actualizar hasta el repintado solicitado. La primera no incluye la interfaz. La segunda incluye otra lectura, el enlace de la tabla y el procesamiento de mensajes. No se estableció un límite de respuesta aceptable. Véanse el [método y las siete observaciones](07-Pruebas.md#rendimiento-con-10000-movimientos).

### Corrección final de FIL-01

En [FrmPlan.cs](../GASTOS%20PERSONALES/Forms/FrmPlan.cs#L107) se valida el período completo antes de consultar los presupuestos. Una entrada de cuatro cifras designa un año válido y se compara con la frontera del guion. La de siete caracteres exige un mes real y coincidencia exacta. El campo vacío elimina solo ese criterio. Los espacios y los formatos parciales, incluido `2026-1`, se rechazan con un aviso en el formulario. Se retiran las filas anteriores al editar y se mantiene la cuadrícula vacía si el filtro sigue siendo inválido al buscar o actualizar.

Los controles reciben nombres para identificarlos en las pruebas sin cambiar su diseño. [FiltrosPresupuestoDia4Tests.cs](../GastosPersonales.TESTS/IntegrationTests/FiltrosPresupuestoDia4Tests.cs) añade seis casos independientes y reutiliza la sesión y la base temporal de la infraestructura existente. Cada caso dispone de quince presupuestos de 2025 a 2027. Se comprueba la recarga tras modificar un límite mediante el servicio y se distingue vaciar el período de limpiar todos los filtros. No se cambiaron las aserciones anteriores, el esquema ni las migraciones.

| Configuración | Inicio en Lima | Aprobadas | Fallidas | Omitidas | Previas conservadas | FIL-01 | Duración | Archivo en TestResults |
|---|---|---:|---:|---:|---:|---:|---:|---|
| Debug x86 | 22:27:34 | 163 | 0 | 0 | 157/157 | 6/6 | 241,6 s | `fil01-20261213-Debug-x86.trx` |
| Debug x64 | 22:31:44 | 163 | 0 | 0 | 157/157 | 6/6 | 206,5 s | `fil01-20261213-Debug-x64.trx` |
| Release x86 | 22:35:21 | 163 | 0 | 0 | 157/157 | 6/6 | 232,8 s | `fil01-20261213-Release-x86.trx` |
| Release x64 | 22:39:22 | 163 | 0 | 0 | 157/157 | 6/6 | 203,2 s | `fil01-20261213-Release-x64.trx` |

La matriz posterior a FIL-01 aprobó 163 casos por configuración, con 652 ejecuciones sin fallos ni omisiones. Los cuatro proyectos se recompilaron por configuración. Las cuatro series terminaron en estado Completed. Se cotejaron los pares de identificador y nombre de los 157 casos anteriores. Cada conjunto de seis casos nuevos coincide con el control dirigido en Debug x64. Ese control se contabiliza por separado.

| Configuración | SHA-256 del TRX posterior a FIL-01 |
|---|---|
| Debug x86 | `9AAA4611E371E218125AA440169EF60BF8EDBCDF4CFBF593A1365C7E43800D8A` |
| Debug x64 | `672EF8F3EF21A454AF42F6C6ED44AD05F571A2515D9E434B55792AE65FAE4499` |
| Release x86 | `9988AB75C984AB49CC0AADBC9FD825205A55A20D036D82215E4BAC1435B9BF1A` |
| Release x64 | `E4C666664619F087ECD09E52F5866CA182B8CDC86131FA6508A365103FD1A0D5` |

La huella conjunta de las entradas de compilación fue `6A6BDCBAA50B3E70DE68B88BD938B8A24AC467B0AA4F411D84013EC25370D23C` antes y después de cada batería. Se verificó que los 16 binarios intermedios son posteriores a la corrección y anteriores al inicio del TRX correspondiente, que tienen la arquitectura esperada y que se corresponden por SHA-256 con los archivos empleados en la prueba. El ejecutable de diagnóstico se generó en cada configuración. Las 85 evidencias previas conservan sus huellas. Los cinco nuevos TRX elevan a 90 el total local ignorado por Git. Véase la [estrategia de regresión](07-Pruebas.md#regresión-fil-01).

## Comprobaciones y pendientes

| Estado | Criterio de aceptación | Valoración de la auditoría |
|---|---|---|
| Implementado dentro del alcance descrito | Cinco módulos disponibles con sesión | Presupuestos, Suscripciones, Préstamos, Inicio y Reportes están integrados en las cuatro capas. La navegación automática cubre los destinos. |
| Implementado con límites | Altas, consultas, revisiones y bajas | El retiro puede ser anulación, cancelación o eliminación según la matriz. RF-015 requiere el último vencimiento acreditado para anular un cobro. No hay una vía autorizada para reconstruir fechas desconocidas. |
| Verificado con datos sintéticos | Pagos vinculados y deuda | El ejemplo financiero, la exclusión de capital y transferencias, la reversión tardía y el rechazo de escrituras obsoletas tienen pruebas específicas. |
| Verificación parcial | RF-007, RF-010 y RF-017 | Las tarjetas y totales principales se conciliaron con una muestra. Contar filas en diez consultas no valida cada celda, gráfico ni combinación de filtros. |
| Pendiente | RNF-006, recuperación | Se ejercitaron respaldos de prueba, reapertura y reversión. Falta restaurar una copia en otro entorno y comprobar el ciclo operativo posterior. |
| Pendiente | Usabilidad y aceptación | Faltan la inspección visual del propietario, la revisión del diseñador en VS 2026, el ensayo de instalación y la definición de tiempos de respuesta aceptables. |

### Riesgos y deuda técnica

| Prioridad de revisión | Hallazgo y evidencia | Siguiente verificación propuesta |
|---|---|---|
| Alta | La autenticación protege el acceso por la aplicación. PBKDF2 no cifra la base ni los respaldos. La auditoría local no ofrece resistencia a un administrador que pueda reescribir el archivo. | Revisar permisos y recuperación en un perfil sintético aislado. No incluir copias ni TRX en publicaciones. |
| Alta | Solo hay evidencia de concurrencia desde dos escritores dentro del mismo proceso, con la misma lectura. El origen del retraso de la barrera anterior sigue indeterminado. | Comprobar procesos independientes, cierres abruptos, archivos bloqueados y errores de permisos. Conservar diagnóstico de inicio de hilos si reaparece. |
| Media | ConsultasPlan materializa el historial completo. La búsqueda por ID vuelve a leerlo y el cálculo y enlace siguen en el hilo de WinForms. | Medir memoria, latencia de interacción y volúmenes mayores antes de decidir sobre consultas específicas, paginación o tareas en segundo plano. |
| Media | FrmReportes asocia reglas a índices de selección. El manejo general de excepciones de Inicio reduce la información diagnóstica. Las pruebas de formularios dependen de nombres, textos y diálogos nativos. | Verificar cada cambio de orden y los mensajes de error. Valorar identificadores estables de conflicto y diagnóstico sin información privada. |
| Baja | El caso gráfico que prueba el presupuesto incluye también la verificación de fecha. Se mantiene el nombre por trazabilidad con los 157 casos. | Separar escenarios al ampliar la batería y registrar la correspondencia de los casos. |

El calendario de amortización individual, el cálculo de tasas, los préstamos otorgados y los cobros automáticos quedan fuera del alcance. La exportación CSV opcional sigue pendiente. La falta de estas funciones se distingue de los defectos reproducidos. No se inició el día 5.

## Pendientes clasificados para el día 5

Esta clasificación deja preparado el trabajo para una autorización posterior. Ninguna actividad del día 5 se inició durante la corrección de FIL-01.

| Prioridad | Área | Evidencia pendiente y decisión |
|---|---|---|
| Alta | Seguridad del almacenamiento | Revisar permisos de los archivos y copias en un perfil aislado. La autenticación local no cifra SQLite. Acordar con el propietario la protección adicional necesaria. |
| Alta | Restauración integral | Recuperar en otro entorno una copia sintética, verificar integridad, saldos, vínculos, acceso y operaciones después de reabrir. |
| Alta | Concurrencia entre procesos | Ensayar dos procesos independientes, bloqueo y terminación inesperada. Las pruebas de hilos en un único proceso no resuelven ese riesgo. |
| Media | Rendimiento | Acordar los límites de respuesta, medir memoria, desplazamiento e interacción prolongada con historiales amplios. El historial sigue cargándose en el hilo de interfaz. |
| Media | Revisión visual | Abrir el diseñador de VS 2026. Verificar contraste, foco, teclado, escalado y visibilidad del aviso de período en las resoluciones previstas. |
| Alta | Pruebas manuales | Recorrer el CRUD y las confirmaciones, contrastar saldos y gráficos, combinar los filtros de los módulos y comprobar la instalación en un perfil aislado. |
| Decisión del propietario | Aceptación | Revisar código, datos de prueba, experiencia y documentación. El propietario puede pedir cambios o rechazar el resultado. Una publicación requiere autorización independiente. |

### Revisión manual del propietario

Utilizar exclusivamente un perfil de pruebas sin datos reales. El arranque normal puede actualizar una base compatible del perfil activo. No usar el perfil que contiene el archivo personal.

- [ ] Abrir el diseñador de FrmPrincipal y revisar foco, teclado, contraste, escalado, mensajes, desplazamiento y resoluciones admitidas.
- [ ] Crear, rectificar y retirar registros de cada módulo. Cancelar antes de confirmar y comprobar el historial. Repetir con dos ventanas, cambio de precio, pago parcial y vencimiento ya cubierto.
- [ ] Conciliar las diez consultas con Inicio y las vistas para iguales fechas, cuentas, categoría, tipo y estado. Revisar meses cortos, límites, anulaciones y cuentas inactivas con fondos.
- [ ] Medir respuesta al desplazar y filtrar durante una sesión larga, consumo de memoria y recuperación ante fallo de lectura posterior a guardar.
- [ ] Ensayar restauración aislada y revisar seguridad, arquitectura, código fuente y documentación. La instalación y distribución siguen sin validar y requieren autorización aparte.

## Retrospectiva provisional

- **Planificación y retrasos.** La secuencia inicial de cinco días agrupó desarrollo, seguridad, cambios de esquema, diseño gráfico y pruebas sin separar la aceptación manual. Hubo trabajo adicional para el CRUD del día 3, la migración V4 y el diagnóstico de concurrencia. No se dispone de un registro que permita atribuir horas a cada causa.
- **Diseño y alcance.** Las protecciones de V3 impedían anular ciertos pagos conservando su historial. También faltaba precisar qué hacer con fechas heredadas, formularios obsoletos y sumas fuera de rango. Los controles de versión del contrato por sí solos no modelaban el cambio de los abonos.
- **Calidad.** La primera matriz de 146 pruebas dejó fuera situaciones que el diagnóstico posterior reprodujo. Además, una espera de infraestructura podía impedir evaluar la transacción. Conviene diseñar primero escenarios adversos con datos límite y separar la sincronización de la corrección del resultado financiero.
- **Para otros proyectos.** Definir antes de estimar una matriz de estados, permisos, historial y recuperación por entidad. Acordar métricas de interacción y datos de carga representativos, reservar tiempo para revisión del propietario y volver a estimar cuando se autorice un cambio de esquema. La retrospectiva final del producto corresponde al momento en que el propietario dé por concluido el desarrollo.

## Estado administrativo

Este commit registra **30 rutas modificadas y 20 nuevas** en `master` a partir del cierre del día 3. El destino autorizado es `origin/master`. La única ruta añadida a las 49 de la auditoría anterior es el archivo de regresión FIL-01. La revisión por extensión, ruta y patrones sobre las 50 candidatas no detectó archivos financieros personales, respaldos, secretos, binarios ni resultados de pruebas. Los números largos encontrados pertenecen a casos sintéticos de desbordamiento de enteros. Esta revisión acotada no constituye una garantía de ausencia de cualquier dato sensible.

Para el cierre se revisaron los cuatro TRX de FIL-01 existentes, sin repetir la batería. Cada archivo conserva la huella indicada en la [matriz final](#corrección-final-de-fil-01), con 163 aprobaciones y cero fallos u omisiones. Se cotejó el estado de las fuentes con la huella registrada antes y después de las cuatro ejecuciones. Se mantienen localmente los 90 TRX, incluidas las evidencias de los fallos históricos y de la interrupción.

Se retiraron espacios finales en 64 líneas de FrmPrincipal.Designer.cs y 27 de FrmPrincipal.resx. Las huellas SHA-256 de ambos archivos son idénticas a las calculadas antes de la edición descontando solo dichos espacios. Se verificaron la lectura XML y la conservación de los recursos. `git diff --check` y el control del índice devuelven 0. Git mantiene un aviso de futura conversión de LF a CRLF en FrmFinanzas.cs. Se dejó ese archivo intacto.

**Conclusión técnica.** FIL-01 queda corregido dentro del alcance comprobado. El cierre registra el estado de los cinco módulos y SQLite V4. Se mantienen los límites del calendario heredado y la incertidumbre sobre el origen del retraso histórico de la barrera. Las [verificaciones pendientes](#pendientes-clasificados-para-el-día-5) incluyen la revisión personal y la aceptación del propietario. No se accedió a bases o respaldos personales, no se inició el día 5 ni se publicó una versión.
