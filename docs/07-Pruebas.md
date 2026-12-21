# Pruebas de FINANCE

Los resultados se conservan por etapa. La [matriz del día 5](14-PruebasFinales.md) documenta la candidata, sus ensayos parciales, el fallo de migración, la conservación de las pruebas históricas y las mediciones de rendimiento. Los resultados siguientes corresponden a sus etapas respectivas.

## Días 1 y 2

En el día 1, MSBuild 18.11 compiló Debug para .NET Framework 4.8 con Visual Studio Community 2026 18.11.0. Se usaron el SDK .NET 11.0.100 para invocar VSTest, MSTest 4.0.2 y System.Data.SQLite.Core 1.0.119.0. El proveedor cargó SQLite.Interop.dll y devolvió SQLite 3.46.1 tanto en proceso x64 como en x86.

En aquella etapa, cada caso de integración abre su propia conexión en memoria con pooling desactivado, habilita FK y libera los recursos. Los scripts completos se envían al proveedor respetando sus transacciones y triggers. La comparación de catálogo ordena los objetos y compara tokens DDL conservando literales, restricciones y orden. Los índices automáticos se reflejan a través de las restricciones que los generan. La prueba unitaria comprueba ese comparador.

## Configuración y organización

El proyecto de pruebas usa el formato SDK, destino net48 y C# 7.3. MSTestSettings.cs habilita el paralelismo por método. UnitTests verifica la comparación del DDL, IntegrationTests contiene los casos de instalación, migración y finanzas, y TestHelpers administra las conexiones y la lectura del catálogo. Cada fila de DataRow genera un resultado independiente.

## Casos ejecutados

| ID | Caso y entrada | Resultado esperado | Resultado observado x64 / x86 |
|---|---|---|---|
| UT-01 | ComparacionConservaLiteralesYOrden: expresiones CHECK con espacios y literales distintos | Ignorar diferencias de formato y detectar cambios de literal u orden | Aprobada / aprobada |
| IN-01 | MotorNativoAdmiteStrict: abrir :memory: y crear Prueba STRICT | Motor ≥ 3.37.0, tabla estricta, módulo nativo cargado | 3.46.1, 64 / 32 bits; aprobada en ambos |
| IN-02 | InstalacionTieneInventarioEIntegridadEsperados: schema.sql | Versión 2, FK activas, 12 tablas STRICT, los 10 índices, 17 triggers y 4 vistas esperados por nombre; integridad ok y cero FK rotas | Aprobada / aprobada |
| IN-03 | SemillaTiene35FilasYSuRepeticionEsIdempotente: dos cargas | En ambas, 21 categorías de gasto, 5 de ingreso, 5 métodos, 4 parámetros y 35 filas en total | Aprobada / aprobada |
| MI-01 | MigraDesdeV1YConservaPresupuesto: presupuesto 7, categoría 8, límite 5432 | V1 con 6/4/3/0 y sin id_cuenta; tras migrar, catálogo equivalente al limpio, datos heredados y FK válidas | Aprobada / aprobada |
| MI-02 | RechazaRepeticionSinCambiosParciales: reaplicar migración a v2 | Error de precondición, versión y catálogo intactos, sin objetos temporales de validación | Aprobada / aprobada |
| MI-03 | RechazaV1ConMovimientoYConservaDatos: movimiento por 123 céntimos | Rechazo, permanencia de v1, catálogo e importe originales | Aprobada / aprobada |
| MI-04 | MigracionConservaLaSemillaCompleta: sembrar v1 y migrar | Conservar todas las columnas y filas de 26 categorías, 5 métodos y 4 parámetros; versión final 2 | Aprobada / aprobada |
| FI-01 | RechazaMovimientoInvalido · importe −1 | Violación de restricción y cero movimientos insertados | Aprobada / aprobada |
| FI-02 | RechazaMovimientoInvalido · importe 0 | Violación de restricción y cero movimientos insertados | Aprobada / aprobada |
| FI-03 | RechazaMovimientoInvalido · fecha 2026-02-30 | Violación de restricción y cero movimientos insertados | Aprobada / aprobada |
| FI-04 | RechazaMovimientoInvalido · tipo INGRESO con categoría de gasto | Violación de restricción y cero movimientos insertados | Aprobada / aprobada |
| FI-05 | RechazaMovimientoInvalido · cuenta nula | Violación de restricción y cero movimientos insertados | Aprobada / aprobada |
| FI-06 | PresupuestoRequiereCategoriaDeGasto: categoría de ingreso | Rechazar presupuesto | Aprobada / aprobada |
| FI-07 | TransferenciaRedistribuyeSaldoSinAlterarFlujo: saldo inicial 10000, gasto 200 y transferencia 300 | Rechazar transferencia a sí misma; saldos 9500 y 300; un único gasto de 200 | Aprobada / aprobada |
| FI-08 | SuscripcionImpideReutilizarMovimientoORepetirPeriodo: dos gastos de 150 | Rechazar período repetido y movimiento reutilizado; pago vinculado de 150 | Aprobada / aprobada |
| FI-09 | PrestamoSeparaCapitalInteresYCostos: deuda 1000+100+20, pago 400+30+10 | Deuda 680, saldo 10560, gasto 40; rechazar exceso en cada componente | Aprobada / aprobada |

## Cobertura de los 20 criterios de aceptación

Los identificadores remiten a los casos de la tabla anterior. Un mismo caso comprueba varios criterios mediante aserciones independientes.

| Criterio | Comprobación | Casos aprobados en ambas arquitecturas |
|---|---|---|
| CA-01 | Abrir conexión SQLite en memoria | IN-01 |
| CA-02 | Cargar la biblioteca nativa de la arquitectura del proceso | IN-01 |
| CA-03 | Crear la base con schema.sql | IN-02 |
| CA-04 | Reconocer las 12 tablas por nombre y comprobar STRICT | IN-02 |
| CA-05 | Reconocer los 10 índices explícitos | IN-02 |
| CA-06 | Reconocer los 17 triggers | IN-02 |
| CA-07 | Reconocer las 4 vistas | IN-02 |
| CA-08 | Leer user_version igual a 2 | IN-02 |
| CA-09 | Comprobar FK activas y cero referencias inválidas | IN-02 |
| CA-10 | Obtener ok de integrity_check | IN-02 |
| CA-11 | Insertar las 35 filas previstas | IN-03 |
| CA-12 | Repetir seed.sql y conservar el recuento por catálogo | IN-03 |
| CA-13 | Migrar de v1 a un catálogo equivalente al de instalación limpia | MI-01 |
| CA-14 | Conservar filas heredadas y contenido completo de la semilla | MI-01, MI-04 |
| CA-15 | Rechazar migración sobre v2 | MI-02 |
| CA-16 | Rechazar migración de v1 con movimientos | MI-03 |
| CA-17 | Rechazar un importe negativo | FI-01 |
| CA-18 | Rechazar categoría incompatible | FI-04 |
| CA-19 | Rechazar transferencia a la misma cuenta | FI-07 |
| CA-20 | Rechazar exceso en capital, interés u otros costos | FI-09 |

## Evidencia de la etapa técnica

| TRX local | Ejecutadas | Aprobadas | Fallidas | Omitidas | Evidencia del módulo cargado |
|---|---:|---:|---:|---:|---|
| `TestResults/etapa-tecnica-x64.trx` | 17 | 17 | 0 | 0 | SQLite.Interop.dll, proceso 64 bits, motor 3.46.1 |
| `TestResults/etapa-tecnica-x86.trx` | 17 | 17 | 0 | 0 | SQLite.Interop.dll, proceso 32 bits, motor 3.46.1 |

Son los mismos 17 casos ejecutados en dos arquitecturas. La compilación final de los cuatro proyectos registró cero errores y cero advertencias. Los TRX son evidencias locales excluidas de Git; los comandos del [README](../README.md) permiten reproducir la ejecución.

El primer ensayo histórico de 16 casos detectó la ausencia de SQLite.Interop.dll en la salida de TESTS. Tras corregir la copia, pasaron 16 casos por arquitectura. La batería de cierre incorpora MI-04 y alcanza los 17 casos documentados arriba.

## Limitaciones y pruebas pendientes

El acceso local y el diagnóstico del ejecutable forman parte de la batería del día 2. La recuperación operativa de un respaldo, la validación en Visual Studio 2022 y la rectificación de pagos históricos (FIN-01) siguen pendientes.


## Verificación del día 2

La batería conserva los 76 casos locales de infraestructura y autenticación. `NavegacionTests` ejecuta un bucle WinForms en STA con un directorio exclusivo de `EntornoSQLite`. Interactúa con los controles reales, el repositorio y el hasher. Reabre el contexto con la misma base sintética después del cierre. Comprueba además el acceso directo denegado, los nombres Unicode y las fechas incompatibles. Los detalles de ejecución y la matriz de compilación están en el [informe de cierre](09-CierreDia2.md).

## Día 3 · Operaciones con sesión y SQLite temporal

Los cuatro proyectos se recompilaron con MSBuild de Visual Studio 2026 para .NET Framework 4.8. Se generó también el ejecutable de diagnóstico por arquitectura para la navegación. Los TRX se conservan localmente en TestResults.

| Configuración | Compilación | Aprobadas | Fallidas | Omitidas | TRX |
|---|---|---:|---:|---:|---|
| Debug x86 | Correcta | 94 | 0 | 0 | final-dia3-Debug-x86.trx |
| Debug x64 | Correcta | 94 | 0 | 0 | final-dia3-Debug-x64.trx |
| Release x86 | Correcta | 94 | 0 | 0 | final-dia3-Release-x86.trx |
| Release x64 | Correcta | 94 | 0 | 0 | final-dia3-Release-x64.trx |

Se cotejaron los nombres con los TRX verificado-dia2 de cada configuración. Se conservaron los 80 casos anteriores y se añadieron 14. Las 376 ejecuciones corresponden a 94 casos distintos.

Incidencia de compilación. En la ronda final, MSBuild devolvió MSB3491 al escribir GastosPersonales.DATA.csproj.CoreCompileInputs.cache en obj/Release. Se recompiló Release x64 con /p:IntermediateOutputPath=obj/Release/x64/ en ambas invocaciones de MSBuild, sin editar proyectos. El motivo del bloqueo del archivo original no se pudo atribuir a un proceso concreto.

| Grupo | Casos nuevos | Evidencia y resultado esperado |
|---|---:|---|
| PrecisionTests | 1 | Conversión exacta, fracción de céntimo y límites de Int64 y decimal |
| OperacionesDia3Tests | 12 | Edición y duplicados, ingresos y gastos, transferencia y conservación del total, FK, fecha con hora, baja concurrente, saldo insuficiente, tres bajas con historial, titular y fechas inválidas, gastos simultáneos, reversión tras insertar y desbordamiento de destino |
| NavegacionTests | 1 | Registro y acceso, apertura de cinco diálogos con grillas enlazadas, cierre de sesión |

La primera matriz de 92 casos por configuración fue anterior a las pruebas de fecha con hora y baja simultánea. La tabla recoge solo la versión final. Las bases temporales financieras usan un verificador sintético para aislar el dominio. El recorrido gráfico usa la autenticación real con datos sintéticos. La prueba de baja admite los dos órdenes serializables y verifica el saldo, el historial y el rechazo de una escritura posterior. Quedan por comprobar visualmente los filtros combinados, la edición desde la grilla y el escalado.

## Intervención extraordinaria del CRUD

### Casos anteriores adaptados

Se conservan los nombres de las pruebas para poder cotejar los TRX, incluso cuando el nombre original menciona V2. Las pruebas directas de los scripts históricos mantienen sus expectativas V1 y V2.

| Caso | Antes | Ahora y motivo |
|---|---|---|
| PublicaCatalogosCompletosYRespetaEdicionesEnV2 | Instalación final en V2 | Instalación final V3 con las mismas 35 filas, sin resembrar ni sobrescribir ediciones |
| MigraConRespaldoVerificadoYReabreComoV2 | De V1 a V2 | Se exige V3 tras reabrir y se mantienen las aserciones de respaldo V1 y configuración heredada. Una prueba nueva exige además la copia V2 |
| ComparaDefinicionesYRespetaLaSemantica (formato) | V2 con espaciado equivalente se abría sin copia | Se verifica V2 sin alterar sus bytes y se exige después copia y migración a V3. Cambios de literales y restricciones continúan rechazándose |
| InterrupcionRealNoPublicaInstalacionParcial (dos etapas) | Reinicio limpio en V2 | Tras interrumpir el proceso se comprueba ausencia de archivo parcial y posterior instalación en V3 |
| DiagnosticoWinFormsUsaProveedorDeLaArquitecturaActual | El ejecutable informaba V2 | Exige V3, proveedor nativo, proceso correspondiente y FK activas |
| BajaConcurrenteConGastoConservaUnResultadoCoherente | Se permitía desactivar con S/ 100 o S/ 99 | El gasto consume S/ 100. La baja antes del gasto se rechaza y después puede prosperar. Se exige un único movimiento, saldo cero, baja final y rechazo de una nueva salida |
| DesactivarPreservaHistorial (cuenta, categoría y método) | S/ 1 de gasto y S/ 99 tras la baja | Solo la cuenta consume los S/ 100. Se verifica también el importe conservado. Categoría y método mantienen S/ 1 y S/ 99 |

El caso RechazaVersionDesconocidaSinReemplazo con el valor 3 sigue rechazando un catálogo V1 rotulado como V3. FalloPosteriorComunicaRespaldoYConservaV2 sigue esperando V2 si la cadena se interrumpe entre los saltos.

### Incidencias de desarrollo

- La primera adaptación dejó una carrera que aún exigía dar de baja con fondos. Se corrigió el escenario descrito arriba.
- Un caso nuevo detectó que VW_FlujoIngresosGastos sumaba una fila anulada. Se agregó el filtro de vigencia y se mantuvo la expectativa de cero filas.
- En la prueba de carrera faltaba reconocer la mayúscula de «Saldo insuficiente». Se distinguió ese rechazo esperado sin cambiar los importes ni la exigencia de un único ganador.
- Se sustituyó una comparación de cantidad por Assert.HasCount ante MSTEST0037. Algunas rondas parciales reutilizaron un TRX de diagnóstico. Las cuatro evidencias finales tienen nombres separados.

### Cobertura de los 27 casos añadidos

- 22 resultados de CrudFinancieroTests.cs, que comparte la clase parcial OperacionesDia3Tests y su entorno temporal. Comprueban referencias actuales y antiguas, control de versión, estados, precisión, concurrencia, flujo, orden histórico y reversión. Incluyen dos variantes de ingreso consumido, con y sin reposición posterior.
- 4 resultados de MigracionV3Tests.cs para copia V2 y cuenta inactiva con saldo, cadena desde V1, rechazo de catálogo V3 alterado y recuperación tras fallo antes de confirmar.
- 1 resultado STA de NavegacionTests.cs. RectificarYAnularDesdeLaGrilla utiliza sesión real sintética, abre Movimientos, comprueba la edición y el motivo obligatorio, cancela y acepta confirmaciones, revisa los saldos en el servicio y comprueba la grilla y los botones tras anular.

### Matriz final del CRUD

Los cuatro proyectos compilaron con MSBuild de Visual Studio 2026 para .NET Framework 4.8. Las duraciones corresponden al intervalo entre inicio y fin de cada TRX, sin compilación. Se cotejaron por nombre los resultados con final-dia3 de la misma configuración.

| Configuración | Aprobadas | Fallidas | Omitidas | Anteriores / nuevas | Tiempo | Archivo local en TestResults |
|---|---:|---:|---:|---:|---:|---|
| Debug x86 | 121 | 0 | 0 | 94 / 27 | 83,77 s | crud-dia3-Debug-x86.trx |
| Debug x64 | 121 | 0 | 0 | 94 / 27 | 80,31 s | crud-dia3-Debug-x64.trx |
| Release x86 | 121 | 0 | 0 | 94 / 27 | 89,51 s | crud-dia3-Release-x86.trx |
| Release x64 | 121 | 0 | 0 | 94 / 27 | 81,18 s | crud-dia3-Release-x64.trx |

Se completaron 484 ejecuciones de 121 casos distintos. No hubo errores ni advertencias del compilador en la matriz final. En Release x64 MSBuild tuvo que reintentar la escritura de GastosPersonales.DATA.csproj.FileListAbsolute.txt en obj/Release/x64 por acceso denegado y continuó correctamente. No se identificó el proceso causante.

[Informe extraordinario](11-CorreccionCRUD.md)


## Día 4 y SQLite V4

### Regresión y adaptación

Se mantienen los nombres de los 121 casos que se comparan con cada archivo local `crud-dia3-<configuración>-<arquitectura>.trx`. Las pruebas de V1, V2 y V3 conservan las comprobaciones de los saltos históricos y de las copias. Se actualizó la expectativa de versión final a 4 en el diagnóstico y el inicializador, el inventario final a 17 tablas, 12 índices explícitos y 65 triggers, y se exige además el respaldo V3 en la cadena desde V1. Continúan las pruebas de rechazo de catálogos alterados, reversión a V2 y bloqueo de cambios directos de pagos vinculados.

### Nuevos casos

| Archivo | Casos | Qué comprueba |
|---|---:|---|
| UnitTests/CalendarioDia4Tests.cs | 10 | Cuatro avances de calendario, cinco umbrales de estado y validaciones de motivo, período y precisión |
| IntegrationTests/Dia4Tests.cs | 13 | Servicios y persistencia en la misma clase parcial de operaciones sintéticas. Incluye dos carreras independientes, una de suscripción y otra de capital pendiente |
| IntegrationTests/MigracionDia4Tests.cs | 1 | V3 sintética con préstamo, pago y suscripción, excepción antes de confirmar, reversión a V3, copia, reintento a V4 y reapertura |
| IntegrationTests/NavegacionTests.cs | 1 | Recorrido STA desde registro y autenticación. Comprueba ocho pestañas de Inicio y una tabla enlazada en cada uno de los cuatro nuevos destinos. Cierra sesión |

Los 13 casos de servicios cubren sesión cerrada, estado vacío, límites y duplicados, períodos, importes vigentes, modificaciones, anulaciones, historial, liberación del período, falta de fondos, fallo en la actualización final y escritores simultáneos. Incluyen liquidación, exceso de cada componente, fechas, método inactivo, versión obsoleta, orden histórico, cuentas inactivas y filtros.

El caso `Dia4EjemploObligatorioYRectificacion` parte de S/ 100, desembolsa S/ 1 000 con S/ 100 de interés y comprueba S/ 1 100 disponibles y adeudados. Tras amortizar S/ 200 y pagar S/ 20 de interés quedan S/ 880 de saldo, S/ 800 de capital, S/ 80 de interés y S/ 880 de deuda. Contrasta el gasto con la vista SQL y verifica cero movimientos artificiales. Rectifica a S/ 100 más S/ 10, comprueba S/ 990, anula el pago, anula el desembolso y recupera la posición inicial.

### Incidencias de desarrollo

La primera tanda de 21 casos incluyó un escenario mal preparado. Intentaba desactivar una cuenta con fondos mediante una operación que debe rechazarla. La prueba ahora exige ese rechazo e inserta por separado una cuenta sintética ya inactiva con saldo. Se mantiene la comprobación de fondos inactivos y se concilia la suma de las tres cuentas. También se corrigieron las advertencias MSTEST0037 con Assert.Contains. Tras la integración visual se resolvieron CS0229 y CS0136 por nombres en conflicto. La comprobación dirigida posterior cubrió 25 casos nuevos y el caso anterior que protege pagos vinculados.

### Reproducción y límites

Usar los [comandos del README](../README.md#compilar-y-ejecutar-las-pruebas) con Debug y Release para x86 y x64 por separado. La ejecución local también separó los intermedios mediante `/p:IntermediateOutputPath=obj/<configuración>/dia4/<arquitectura>/` en ambas llamadas a MSBuild. Las pruebas usan EntornoSQLite con rutas temporales independientes. Las evidencias TRX de TestResults se mantienen locales y pueden contener información del equipo.

La equivalencia de importes se verifica sobre la consulta común y las vistas, sin inspección visual de todos los controles. El recorrido automatizado no acredita la legibilidad con DPI altos, el diseñador de Visual Studio ni el uso manual de cada botón. Permanecen pendientes la revisión con teclado y escalado y la medición de memoria e interacción sostenida con historiales extensos.

### Matriz inicial del día 4

| Configuración | Compilación | Aprobadas | Fallidas | Omitidas | Anteriores + nuevas | Duración TRX | Evidencia local en TestResults |
|---|---|---:|---:|---:|---:|---:|---|
| Debug x64 | 4 proyectos | 146 | 0 | 0 | 121 + 25 | 156,7 s | dia4-Debug-x64.trx |
| Debug x86 | 4 proyectos | 146 | 0 | 0 | 121 + 25 | 168,8 s | dia4-Debug-x86.trx |
| Release x64 | 4 proyectos | 146 | 0 | 0 | 121 + 25 | 154,2 s | dia4-Release-x64.trx |
| Release x86 | 4 proyectos | 146 | 0 | 0 | 121 + 25 | 152,6 s | dia4-Release-x86.trx |

**146 casos distintos y 584 ejecuciones aprobadas**, sin fallos ni omisiones. Los tiempos corresponden a inicio y fin de cada TRX, sin la compilación. Se comprobó la arquitectura de los cuatro binarios intermedios en cada configuración. MSBuild compiló la solución y el ejecutable de diagnóstico. No se abrió el diseñador del IDE.

## Auditoría extraordinaria del 13 de diciembre de 2026

### Evidencias anteriores conservadas

Los archivos están en `TestResults/`, excluidos de Git. El resultado global del TRX importa incluso si cada resultado individual visible figura como aprobado.

| Archivo o grupo | Observación antes de la nueva matriz |
|---|---|
| `dia4-*.trx` | Los cuatro controles iniciales contienen 146 aprobaciones por configuración. |
| `diagnostico-calidad4-Debug-x64.trx` | Fallaron los cuatro casos. Se aceptaba un segundo abono sobre una revisión obsoleta, se cobraba tras cambiar el contrato, se rechazaba completar la fecha ausente y el inicializador admitía un total de deuda promovido a REAL. |
| `control-calidad4-Debug-x64.trx` | Control dirigido posterior con 31 aprobaciones. |
| `interfaz-calidad4-Debug-x64.trx` | Serie interrumpida. El motor indicó bloqueo del proceso anfitrión. Conserva nueve resultados individuales aprobados y estado general Failed. El registro por sí solo no identifica la causa del bloqueo. |
| `modal-calidad4-Debug-x64.trx` y `verificacion-calidad4-Debug-x64.trx` | Una y once aprobaciones dirigidas, respectivamente. Se conservó la evidencia interrumpida. |
| `calidad4-Debug-x64.trx` | 157 aprobaciones. |
| `calidad4-Debug-x86.trx`, `calidad4-Release-x86.trx` y `calidad4-Release-x64.trx` | 156 aprobaciones y un fallo en cada archivo. Tiempo agotado en el caso de suscripción. |
| `barrera-calidad4-Debug-x86.trx` | Tres aprobaciones dirigidas con el cambio de sincronización antes de la reanudación. |

### Once casos añadidos a los 146

Todos los nombres de esta tabla llevan el prefijo `CalidadDia4`. Las comprobaciones adicionales se integraron en los casos relacionados. Cada ejecución emplea datos sintéticos.

| Caso | Oráculo y límite de la verificación |
|---|---|
| EntradaMonetariaExactaSinRedondeo | 125,51 y 125.51 producen el mismo decimal. Se ensayan el máximo entero en céntimos, un céntimo de exceso, precisión indebida, separadores mezclados, exponente y carácter nulo. |
| EditorPresupuestoCancelacionYGuardadoConComa | El editor real descarta el alta al responder negativamente y guarda S/ 42,15 al confirmar. Se verifica también el campo de fecha de un servicio con enero ya cubierto, la persistencia del nuevo mes mediante el servicio, el bloqueo posterior del campo y el saldo sin un segundo cobro. |
| VencimientoHeredadoLoIndicaElTitular | Se rechaza un mes ya pagado, se admite una fecha posterior, se conserva el historial sin fechas inventadas y se bloquea la anulación sin acreditación. |
| AbonosParcialesExigenReleerLaDeuda | El segundo intento obsoleto se rechaza. Tras una lectura nueva, un segundo abono intencional reduce la deuda de S/ 995 a S/ 890. |
| PagoParcialConDosEscritoresYLaMismaLectura | Dos abonos que cabrían por importe compiten con la misma revisión. Solo se registra uno y quedan S/ 995 de saldo y deuda. |
| NoCobraDesdeUnaSuscripcionDesactualizada | Cambiar el precio de S/ 15 a S/ 30 invalida la solicitud anterior. Se mantienen S/ 100 y cero pagos. El caso inicial de historial también verifica un pago anterior de S/ 15. |
| NoReabreSiElDetalleDeDeudaDesborda | Se fuerza un total REAL con un céntimo más el entero máximo. Deben fallar tanto la reapertura de V4 como la lectura del informe. |
| V3DesbordadaNoSePublicaComoV4 | La prueba de migración existente exige conservar versión 3, importe original y ausencia de RevisionPlan tras el rechazo. |
| RectificacionTardiaRevierteMovimientoVinculoYAuditoria | Se provoca un error al actualizar la suscripción. Se comprueban pago, versión, fecha, saldo, auditorías y claves foráneas tras la reversión. |
| InicioYDiezReportesConOperacionesRealesDePrueba | Sobre datos sintéticos se comparan las tarjetas y totales, se cuentan filas de diez consultas y se ensayan invalidación, actualización y limpieza del filtro de tipo. Otro entorno mide la actualización de 10.000 filas. |
| ConciliacionConDiezMilMovimientos | Se comprueban 10.000 partidas, 20 filas recientes, ingresos, gastos, consumo, saldo y dos valores obtenidos de vistas SQLite. |

### Investigación de la barrera

Las tres trazas antiguas señalan `Dia4DosEscritoresUnSoloPago (True)`, línea 231 de la revisión anterior de Dia4Tests.cs, con TimeoutException dentro de AggregateException. La espera previa a Guardar agotó el plazo de sincronización. La duración total del caso incluye otras operaciones y ambas tareas. Estos TRX no registran cuándo se despachó cada tarea ni la disponibilidad del grupo de hilos. La saturación del grupo es una hipótesis. No hay evidencia suficiente para atribuir el fallo original a SQLite, a una arquitectura concreta ni al planificador.

La reanudación encontró ya guardado el uso de `TaskCreationOptions.LongRunning` con el planificador predeterminado. Se mantuvieron el paralelismo de MSTest, dos solicitudes de una misma lectura, una barrera de dos participantes, **20 segundos**, dos intentos y espera de ambos resultados. Se registra la llegada desde el lanzamiento y el tiempo dentro de la barrera por hilo. Se exigen dos identificadores distintos fuera del grupo compartido, un ganador, un rechazo explícito sin excepción interna y el avance exacto de una revisión. La barrera sincroniza la salida hacia el servicio. No presupone un solapamiento concreto dentro del motor.

| Competencia | Rechazo exacto que admite la prueba | Efecto verificado |
|---|---|---|
| Mismo período | El registro cambió de versión. Actualiza la suscripción antes de continuar. | Un pago y saldo de S/ 85 |
| Capital completo | Los pagos han cambiado. Actualiza la deuda antes de continuar. | Un abono y saldo de S/ 100 |
| Abono parcial de S/ 100 más S/ 5 | Los pagos han cambiado. Actualiza la deuda antes de continuar. | Un abono, deuda y saldo de S/ 995 |

Un rechazo por fondos, duplicado genérico, bloqueo, restricción SQL o error de almacenamiento no satisface estas condiciones. Para repetir las tres carreras se añade al comando de prueba del README, antes de `--logger`, el filtro `--filter "FullyQualifiedName~Dia4DosEscritoresUnSoloPago|FullyQualifiedName~CalidadDia4PagoParcialConDosEscritores"`. La primera selección incluye dos filas de datos.

### Verificación de la matriz anterior a FIL-01

| Configuración | Proyectos | Aprobadas | Fallidas | Omitidas | Nombres del primer cierre | Duración | TRX local |
|---|---:|---:|---:|---:|---:|---:|---|
| Debug x86 | 4 | 157 | 0 | 0 | 146/146 | 213,1 s | `cierre-qa4-20261213-Debug-x86.trx` |
| Debug x64 | 4 | 157 | 0 | 0 | 146/146 | 160,5 s | `qa4-20261213-Debug-x64.trx` |
| Release x86 | 4 | 157 | 0 | 0 | 146/146 | 212,8 s | `qa4-20261213-Release-x86.trx` |
| Release x64 | 4 | 157 | 0 | 0 | 146/146 | 183,0 s | `qa4-20261213-Release-x64.trx` |

Cada TRX completo terminó con estado Completed y 157 nombres distintos. Se compararon por configuración los pares de identificador y nombre de los 146 casos originales. No faltó ninguno y se añadieron 11. Se cotejaron también los nombres de los 121 casos del día 3 y de las primeras baterías de 157. Esto acredita continuidad del inventario. Para las aserciones se revisaron además los cambios visibles del código y la nueva instrumentación. No hay una instantánea de código independiente por cada TRX histórico.

| Configuración | En batería | Repeticiones dirigidas | Rechazos exactos | Llegada máxima | Espera máxima |
|---|---:|---:|---:|---:|---:|
| Debug x86 | 3 | 4 × 3 | 15/15 | 3 ms | 5 ms |
| Debug x64 | 3 | 4 × 3 | 15/15 | 8 ms | 5 ms |
| Release x86 | 3 | 4 × 3 | 15/15 | 40 ms | 6 ms |
| Release x64 | 3 | 4 × 3 | 15/15 | 10 ms | 7 ms |

Las 60 carreras son 12 incluidas en las baterías finales y 48 adicionales. En cada una se comprobaron dos identificadores diferentes, ambos fuera del grupo compartido, y revisión 0 a 1. Las llegadas se miden desde el lanzamiento del par. Los tiempos están en milisegundos enteros. El máximo observado no garantiza el comportamiento bajo todas las cargas.

- Los TRX dirigidos se llaman `carrera-qa4-20261213-<configuración>-<arquitectura>-<1..4>.trx`. Para Debug x86 se utiliza el prefijo `carrera-final-qa4-`.
- Antes de ajustar el editor se generaron `previa-qa4-20261213-Debug-x86.trx` con cinco aprobaciones, `qa4-20261213-Debug-x86.trx` con 157 y cuatro tandas de tres carreras. Son controles previos. La matriz utiliza la recompilación posterior de Debug x86 para comparar las mismas fuentes.
- Se conservan las huellas SHA-256 de los cuatro TRX de la auditoría previa en el [informe de auditoría](12-CierreDia4.md#matriz-de-verificación).

### Rendimiento con 10.000 movimientos

Tiempos en **milisegundos**. Cada medición excluye la creación de la base, la autenticación y la inserción en bloque. Se generan 5.000 ingresos de S/ 0,02 y 5.000 gastos de S/ 0,01. Se comprueban S/ 100 de ingresos, S/ 50 de gastos y, en la conciliación, un saldo de S/ 150 con S/ 100 iniciales.

| Ejecución | Leer | Leer + flujo + 20 | Actualizar | Hasta repintado |
|---|---:|---:|---:|---:|
| Debug x86 | 909 | 919 | 176 | 393 |
| Debug x64 | 532 | 540 | 73 | 279 |
| Release x86 | 743 | 748 | 175 | 344 |
| Release x64 | 837 | 851 | 148 | 385 |
| Release x64 aislada 1 | 45 | 55 | 58 | 248 |
| Release x64 aislada 2 | 45 | 55 | 58 | 232 |
| Release x64 aislada 3 | 37 | 45 | 57 | 248 |

- **Leer** mide PlanService.Leer, con acceso SQLite y materialización de modelos. **Leer + flujo + 20** es el tiempo acumulado hasta sumar y ordenar para obtener las primeras 20 partidas. No es una medición de SQL puro.
- **Actualizar** mide desde PerformClick hasta el retorno síncrono del botón en FrmReportes, con una lectura nueva y el enlace de las 10.000 filas. **Hasta repintado** cuenta desde el mismo inicio hasta solicitar Refresh de tabla y totales y procesar mensajes. Se exige al menos un evento Paint, el recuento de filas y los totales. No estima el tiempo hasta la presentación física en pantalla, la apertura inicial o el desplazamiento.
- Las dos primeras columnas proceden de una base con presupuesto y las otras de otra base con el formulario abierto. Las pruebas de integración pueden coincidir con otros métodos. NavegacionTests usa DoNotParallelize. Son muestras distintas con distinta carga. Restar sus tiempos para calcular el costo del dibujo sería incorrecto.

En las cuatro baterías, la lectura tardó de 532 a 909 ms y la respuesta hasta el repintado, de 279 a 393 ms. Al ejecutar solo los dos casos de volumen en Release x64, los intervalos fueron de 37–45 ms y 232–248 ms, respectivamente. Las tres tandas dirigidas están en `volumen-qa4-20261213-Release-x64-1.trx` a `-3.trx`. La variación no identifica por sí misma una causa. Tres muestras no permiten establecer percentiles fiables. No se fijó un umbral de aceptación ni se midieron memoria, desplazamiento o tiempos en otros equipos.

## Regresión FIL-01

La batería de 157 casos y sus mediciones se mantienen como antecedentes. Para verificar la corrección se añadió [FiltrosPresupuestoDia4Tests.cs](../GastosPersonales.TESTS/IntegrationTests/FiltrosPresupuestoDia4Tests.cs) en la clase parcial NavegacionTests. Los seis métodos se ejecutan en STA con FrmPlan y un entorno SQLite temporal independiente por caso. Se generan los doce meses de 2026 para una categoría, otro presupuesto de enero para una segunda categoría y dos registros de control en diciembre de 2025 y enero de 2027.

| Método | Resultado exigido |
|---|---|
| Fil01AnioCompletoSinPeriodosDeOtrosAnios | El filtro 2026 devuelve 13 registros de las dos categorías, con los doce meses y sin los dos años vecinos. |
| Fil01EneroYDiciembreExactos | Enero devuelve sus dos registros y diciembre uno. |
| Fil01VacioYLimpiarRestablecenLosPeriodos | El campo vacío permite todos los períodos. Limpiar elimina también los criterios de categoría y búsqueda. |
| Fil01RechazaMesCeroYMesTrece | Buscar y Actualizar muestran el aviso, sin filas ni origen de datos, para los meses 00 y 13. |
| Fil01IncompletosYNoNumericosRetiranResultadosPrevios | Tras una búsqueda válida, escribir 2026-1 retira la lista y no trae octubre a diciembre. Se comprueban además años incompletos, letras, espacios, separadores, longitud incorrecta y año cero. Tras corregir el dato, se recuperan los resultados. |
| Fil01CombinaCategoriaIdentificadorYPeriodoAlActualizar | Se cruzan categoría, ID y período. Un cambio de S/ 50 a S/ 85 desde el servicio se refleja al actualizar sin perder los criterios. Cambiar la categoría excluye el registro y vaciar solo el período respeta la selección. |

El control dirigido `previa-fil01-20261213-Debug-x64.trx` aprobó seis pruebas. Para repetirlo se añade `--filter "FullyQualifiedName~Fil01"` antes de `--logger` al [comando del README](../README.md#compilar-y-ejecutar-las-pruebas). Las cuatro baterías siguientes se ejecutaron sin filtro y con nombres de TRX nuevos.

| Configuración | Inicio en Lima | Aprobadas | Fallidas | Omitidas | Previas conservadas | FIL-01 | Duración | Archivo en TestResults |
|---|---|---:|---:|---:|---:|---:|---:|---|
| Debug x86 | 22:27:34 | 163 | 0 | 0 | 157/157 | 6/6 | 241,6 s | `fil01-20261213-Debug-x86.trx` |
| Debug x64 | 22:31:44 | 163 | 0 | 0 | 157/157 | 6/6 | 206,5 s | `fil01-20261213-Debug-x64.trx` |
| Release x86 | 22:35:21 | 163 | 0 | 0 | 157/157 | 6/6 | 232,8 s | `fil01-20261213-Release-x86.trx` |
| Release x64 | 22:39:22 | 163 | 0 | 0 | 157/157 | 6/6 | 203,2 s | `fil01-20261213-Release-x64.trx` |

La matriz posterior a FIL-01 aprobó 163 casos por configuración, con 652 ejecuciones sin fallos ni omisiones. El control de antigüedad exigió binarios posteriores al cambio de código y anteriores al inicio de las pruebas. Se usó `obj/<configuración>/fil01/<arquitectura>/` para los intermedios. Se compararon la arquitectura y el contenido de las salidas con el de los archivos ejecutados. La huella conjunta se calcula sobre las rutas ordenadas y sus SHA-256 de fuentes, configuraciones, recursos, proyectos, solución y scripts del repositorio. Se excluye la documentación de ese cálculo.

Los [resultados de cierre](12-CierreDia4.md#corrección-final-de-fil-01) incluyen huellas y las [tareas pendientes](12-CierreDia4.md#pendientes-clasificados-para-el-día-5). El recorrido automatizado comprueba eventos de los botones, datos y texto del aviso. La legibilidad y la interacción manual con teclado requieren revisión del propietario.

### Observaciones de rendimiento posteriores a FIL-01

Tiempos en milisegundos de las pruebas existentes con 10.000 movimientos sintéticos durante cada batería completa. Se mantiene el [método de las mediciones anteriores](#rendimiento-con-10000-movimientos).

| Configuración | Lectura | Lectura, flujo y 20 filas | Actualizar | Hasta repintado |
|---|---:|---:|---:|---:|
| Debug x86 | 710 | 717 | 175 | 410 |
| Debug x64 | 858 | 865 | 150 | 409 |
| Release x86 | 892 | 900 | 168 | 380 |
| Release x64 | 833 | 847 | 65 | 311 |

Son observaciones bajo carga en entornos de prueba independientes. Siguen pendientes los criterios de aceptación de respuesta, el consumo de memoria y la experiencia durante una sesión prolongada.
