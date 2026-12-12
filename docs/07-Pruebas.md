# Pruebas de los días 1 y 2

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
