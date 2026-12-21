# FINANCE · Pruebas de la candidata del día 5

## Matriz del 19 de diciembre de 2026

Se reconstruyeron los cuatro proyectos para cada combinación con MSBuild 18.12.3.55912. Se preparó el ejecutable de diagnóstico correspondiente antes de cada prueba con .NET Framework 4.8, SDK 11.0.101, VSTest y MSTest 4.0.2. No se restauraron ni actualizaron paquetes durante esta intervención. Las salidas de compilación finales no informaron errores ni advertencias. La matriz se ejecutó por línea de comandos. No se abrió el diseñador del IDE.

| TRX local en TestResults | Descubiertas | Aprobadas | Fallidas | Omitidas | Segundos TRX | Casos previos ausentes | Nuevas |
|---|---:|---:|---:|---:|---:|---:|---:|
| `dia5-cierre01-Debug-x64.trx` | 180 | 180 | 0 | 0 | 226 | 0 | 17 |
| `dia5-cierre01-Debug-x86.trx` | 180 | 180 | 0 | 0 | 293 | 0 | 17 |
| `dia5-cierre01-Release-x64.trx` | 180 | 180 | 0 | 0 | 233 | 0 | 17 |
| `dia5-cierre01-Release-x86.trx` | 180 | 180 | 0 | 0 | 289 | 0 | 17 |

**Resultado acumulado de la matriz final** — 180 casos por combinación, 720 ejecuciones, cero fallos y cero omisiones. El tiempo corresponde al intervalo entre inicio y fin registrado en el XML, redondeado al segundo. Los grupos se ejecutaron por parejas con cuatro trabajadores por proceso. Se usaron bases sintéticas independientes. Las pruebas gráficas y de recuperación excluyen el paralelismo dentro de cada host cuando corresponde.

Antes y después de cada tanda se calculó la misma huella de las fuentes de compilación, incluidos archivos nuevos no ignorados.

```text
D8AE4A94EC57E0C174AAF631FC2914CCEFA969EA50ED8ACD66F79FE0A0C08579
```

Para reproducir la huella en PowerShell 7 desde la raíz, usar la lista de archivos rastreados y nuevos no ignorados, ordenados y sin duplicados. Se excluyen documentos y salidas de compilación.

```powershell
$paths=git -c core.quotepath=false ls-files -co --exclude-standard | Where-Object {$_ -match '\.(cs|csproj|slnx|sql|resx|settings|resources|ico|png|jpg|targets|props)$|/(App|packages)\.config$'} | Sort-Object -Unique
 $items=foreach($p in $paths){ "$p "+(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash }
 [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes(($items -join [char]10))))
```

Las instrucciones de compilación y ejecución están en [README](../README.md). Los cuatro ejecutables de diagnóstico informaron el proceso solicitado, SQLite 3.46.1, user_version 5 y foreign_keys 1. Los diagnósticos separados de las carpetas Release salieron con código cero para x86 y x64 tras comprobar el icono, la creación, el registro, la reapertura y la autenticación. Las pruebas de navegación ejercitan WinForms con conexión inyectada en su propio host. La aprobación de los binarios en una máquina distinta sigue pendiente.

### Integridad de las evidencias

| TRX final | SHA-256 |
|---|---|
| dia5-cierre01-Debug-x64.trx | `E0BB8309C7BF54ED0A7FFEF88FF4CCAA215DAE657A259E00C298C0FDCC405139` |
| dia5-cierre01-Debug-x86.trx | `2566A5E73C80E2306B4B9F8B35A54665269273F3B00E91DE43F07E16B88C8EC9` |
| dia5-cierre01-Release-x64.trx | `71289C9BEDF1F4F2C5BB74B94EDE53A310467F2909F50D0F28FE45FD117C2ECD` |
| dia5-cierre01-Release-x86.trx | `F786DFFA1CA524A4C3820E4B0B77BB2048A09F15488BC7FC15B011519D07E6EA` |

La comparación con cada `fil01-20261213-*.trx` se hizo por multiconjunto de nombres, con distinción de mayúsculas. Se conservaron 163 por configuración. Las expectativas de instalación y diagnóstico siguen el esquema final V5 y el inventario de 19 tablas, 12 índices explícitos, 82 triggers y 7 vistas. Se comprueba también el respaldo V4 al migrar. Los casos de reversión siguen exigiendo la versión previa al salto fallido. La carga de volumen conserva 10.000 filas por defecto y admite cantidades explícitas en la medición nueva. No se ampliaron los límites de concurrencia.

Los 90 archivos de la auditoría de limpieza del 13 de diciembre mantienen sus SHA-256, incluidos resultados fallidos e interrumpidos. Se añadieron cinco pilotos y cuatro TRX de matriz. El total local es de 99. Los pilotos abarcan compilaciones intermedias y no se suman a los resultados de la candidata.

| Piloto | Total | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|---:|
| dia5-piloto01-Debug-x64.trx | 80 | 14 | 66 | 0 |
| dia5-piloto02-Debug-x64.trx | 80 | 80 | 0 | 0 |
| dia5-piloto03-Debug-x86.trx | 20 | 20 | 0 | 0 |
| dia5-piloto04-Debug-x64.trx | 14 | 14 | 0 | 0 |
| dia5-piloto05-Debug-x86.trx | 3 | 3 | 0 | 0 |

En el primer piloto se retiró VW_Dependencia antes de renombrar AuditoriaFinanciera. SQLite volvió a analizar TR_Cuenta_Apertura y la vista ausente impidió inicializar. En 64 resultados figuró el trigger. Otras dos pruebas de publicación y limpieza recibieron SQLiteException antes del punto de fallo esperado. Se conservó la vista hasta después del renombrado. El segundo piloto repitió los 80 casos y pasó. El tercero cubrió navegación, migración y conexión en x86. El cuarto ejercitó diez regresiones financieras y cuatro de recuperación. El quinto comprobó las tres regresiones de interfaz y rendimiento.

## Regresiones añadidas

### FinanzasDia5Tests.cs

- `Dia5GastoEliminadoRecuperaSaldoSinDobleDevolucion`
- `Dia5PrevalidarSalidasYRevalidarAlConfirmar`
- `Dia5CambioDeCuentaYBajaDeIngresoEditado`
- `Dia5BajaBloqueadaSiElIngresoYaSeConsumio`
- `Dia5TransferenciaRectificadaSeRetiraEnAmbasCuentas`
- `Dia5PagoDeServicioSeRetiraJuntoAlGasto`
- `Dia5AbonoBorradoNoReciclaRevisionYLiberaPrestamo`
- `Dia5EdicionContraEliminacionUnSoloGanador`
- `Dia5CierreDeProcesoRevierteEscrituraYDejaBaseIntegra`
- `Dia5ProcesoIndependienteNoPuedeGastarDosVeces`

### RecuperacionDia5Tests.cs

- `Dia5CopiaAnteriorAlCambioConservaLaClaveNueva`
- `Dia5RestauracionInterrumpidaRecuperaElOriginal`
- `Dia5BloqueaArchivoCorruptoAjenoIncompatibleYSinSesion`
- `Dia5V4ConAuditoriaRevierteLuegoMigraYAdmiteRestauracion`

### InterfazDia5Tests.cs

- `Dia5InterfazImpideConfirmarSobregiroYPermiteEliminar`
- `Dia5ConfiguracionProtegeCamposYConservaAccionesAlEscalar`
- `Dia5MedicionConsultaReporteFormularioYDesplazamiento`

El ensayo de procesos independientes disputa dos gastos de S/ 75 con solo S/ 100 disponibles. Exige una sola escritura y saldo de S/ 25. En otro ensayo se termina un proceso de prueba con una transacción abierta que cambia una configuración y se exige recuperar el valor original. La carrera entre edición y baja utiliza dos hilos dedicados, barrera de 20 segundos y una sola operación ganadora. Son escenarios concretos. No simulan un corte eléctrico, una corrupción de disco o todos los órdenes de ejecución.

## Verificación adicional del inventario

Se utilizó el inicializador de la candidata Release x64 con un directorio temporal único y la limpieza de EntornoSQLite. Una primera invocación auxiliar desde PowerShell Core falló al resolver File.SetAccessControl de .NET Framework. El directorio se retiró. La ejecución compatible en Windows PowerShell Desktop x64 permitió leer todas las cantidades y confirmó la retirada del segundo directorio. Este control adicional no es un caso MSTest.

| Comprobación | Resultado |
|---|---|
| user_version, integrity_check, filas de foreign_key_check | 5, ok, 0 |
| Tablas STRICT, índices explícitos, triggers, vistas | 19, 12, 82, 7 |
| Categoria, MetodoPago, Configuracion | 26, 5, 4 |
| Usuario, Cuenta, Movimiento, Transferencia, Presupuesto | 0 en cada tabla |
| Suscripcion, PagoSuscripcion, Prestamo, PagoPrestamo | 0 en cada tabla |
| AuditoriaFinanciera, CambioCatalogo, OrdenFinanciero, RegistroServicio, RevisionPlan, IdentidadFinanciera, BajaFinanciera | 0 en cada tabla |

## Mediciones de volumen

El criterio automatizado exige cardinalidad exacta, conciliación en céntimos, acceso a la última fila y verificación final de la base. La carga alterna ingresos de dos céntimos y gastos de uno sobre S/ 100. La preparación queda fuera del cronómetro. Cada tamaño se mide una vez por configuración sobre una base creciente. Sin un umbral de servicio acordado, se informa el tiempo observado y no se otorga una aprobación de rendimiento.

- **Consulta** mide PlanService.Leer con materialización del informe.
- **Informe** mide el cálculo del flujo y recuento de partidas filtradas ya cargadas. Un cero indica duración inferior a la resolución en milisegundos.
- **Apertura** incluye construcción de FrmReportes, otra lectura, vinculación, procesamiento de eventos y repintado solicitado. Incluye trabajo de consulta y no debe sumarse a la primera columna.
- **Desplazamiento** mide el salto a la última fila y repintado, sin simular desplazamiento continuo.
- **Memoria** recoge los MiB privados del proceso de pruebas con el formulario abierto. Incluye el host, objetos previos y el informe independiente. No equivale a un pico exclusivo ni demuestra ausencia de fugas.

| Configuración | Filas | Consulta ms | Informe ms | Apertura ms | Desplazamiento ms | Memoria MiB |
|---|---:|---:|---:|---:|---:|---:|
| Debug x64 | 100 | 4 | 0 | 564 | 210 | 85 |
| Debug x64 | 1000 | 6 | 0 | 1452 | 687 | 86 |
| Debug x64 | 10000 | 30 | 2 | 1649 | 200 | 109 |
| Debug x64 | 100000 | 331 | 27 | 1695 | 303 | 326 |
| Debug x86 | 100 | 3 | 0 | 728 | 206 | 55 |
| Debug x86 | 1000 | 10 | 0 | 691 | 235 | 56 |
| Debug x86 | 10000 | 30 | 3 | 738 | 241 | 66 |
| Debug x86 | 100000 | 358 | 39 | 1680 | 254 | 181 |
| Release x64 | 100 | 2 | 0 | 726 | 324 | 91 |
| Release x64 | 1000 | 6 | 0 | 696 | 193 | 90 |
| Release x64 | 10000 | 31 | 1 | 644 | 228 | 104 |
| Release x64 | 100000 | 357 | 25 | 1890 | 244 | 292 |
| Release x86 | 100 | 4 | 0 | 2421 | 901 | 57 |
| Release x86 | 1000 | 6 | 0 | 2368 | 1066 | 58 |
| Release x86 | 10000 | 33 | 2 | 1940 | 205 | 66 |
| Release x86 | 100000 | 395 | 37 | 930 | 147 | 157 |

A 100.000 movimientos la consulta tardó de 331 a 395 ms y la apertura de 930 a 1.890 ms. El caso más lento de apertura fue de 2.421 ms con 100 filas en Release x86. El desplazamiento llegó a 1.066 ms con 1.000 filas. El orden de los tiempos varía entre tandas, con otros procesos activos y sin calentamiento controlado. No hay evidencia para atribuir esos picos a una causa única. Revisar repetidamente en destino, en frío y en caliente, registrando percentiles, memoria después de cerrar y tiempos de operaciones de escritura.

## Pendientes de validación

El escalado de Configuración se simuló con Form.Scale y la prueba revisó intersección entre controles visibles hermanos, acciones y campos protegidos. No certifica DPI nativo de Windows, todos los formularios, recortes de texto, usabilidad del teclado o fidelidad del diseñador. El cambio de contraseña y los respaldos se comprobaron en servicios y almacenamiento. Los selectores y la experiencia completa requieren el [recorrido manual del propietario](13-CierreDia5.md#lista-de-aceptación-del-propietario).

## Matriz anterior · AceptacionDia5-02

Se encontraron 103 TRX al inicio. Se conservan el piloto de 10 casos y tres ejecuciones completas de estabilización. No se encontró TRX completo de la primera ejecución Debug x86. Al cambiar la huella de las fuentes se repitió toda la matriz. Hay 111 TRX locales. La huella SHA-256 del inventario de fuentes, proyectos, recursos y SQL antes y después de cada configuración fue `1E8EDAC28A3259733F42B24078553E90FCA4C5031FF71AA4AF255BF8D736DE29`. Visual Studio 2026 18.12.2 mediante devenv.com recompiló Debug Any CPU con cuatro proyectos correctos, cero errores y cero omitidos. Sin advertencias de código propio observadas.

| TRX en TestResults | Aprobadas | Fallidas | Omitidas | Duración VSTest |
|---|---:|---:|---:|---:|
| final2-Debug-x86.trx | 186 | 0 | 0 | 6 min 29 s |
| final2-Debug-x64.trx | 186 | 0 | 0 | 5 min 20 s |
| final2-Release-x86.trx | 186 | 0 | 0 | 6 min 23 s |
| final2-Release-x64.trx | 186 | 0 | 0 | 4 min 52 s |

Se compararon los nombres con los 180 del cierre inicial más ERROR-06. Ninguno ausente. Las cinco regresiones cubren identidad y daño, reversión, revocación, aislamiento y bloqueo con terminación del proceso. La navegación automatizada usa el ejecutable de diagnóstico cotejado con cada salida y una conexión sintética. Cubre alta, acceso, reapertura, menú de diez módulos, edición, anulación y baja desde grilla. Los ensayos de servicios y repositorios cubren saldos, ingresos, gastos, transferencias, presupuesto, servicios, préstamos, abonos, Inicio, reportes y restauración V4 y V5. No acreditan cada interacción manual.

Ambas carpetas Release pasaron --diagnostico-candidato con código 0, icono, registro, reapertura, acceso, SQLite 3.46.1, esquema 5, claves foráneas activas y biblioteca nativa de la arquitectura solicitada. Véase el [manual](15-ManualDeInstalacion.md) para las huellas y el ensayo interactivo pendiente.

## Dashboard · AceptacionDia5-03

Se conservan 126 TRX locales. Los pilotos das-pre1 a das-pre5 incluyen el ciclo inicial aprobado, una interrupción del host por confirmación modal, una discrepancia de saldo, una selección de referencia incompleta en el ensayo y las diez diferencias reproducidas. Los dos pilotos das-post aprobaron. La matriz das-final1 precede al reenvío de eventos desde Pagos. La definitiva es das-final2. Huella de fuentes CC8561F50F5BC3363F603D68F1918144DD047F753FE83FF137F4EAD8EC79E12A.

| TRX | Aprobadas | Fallidas | Omitidas | Duración |
|---|---:|---:|---:|---|
| das-final2-Debug-x86.trx | 190 | 0 | 0 | 8 min 21 s |
| das-final2-Debug-x64.trx | 190 | 0 | 0 | 6 min 31 s |
| das-final2-Release-x86.trx | 190 | 0 | 0 | 7 min 42 s |
| das-final2-Release-x64.trx | 190 | 0 | 0 | 6 min 36 s |

Las cuatro conservan los nombres de los 186 casos anteriores. Release x86 reintentó el acceso al archivo intermedio FileListAbsolute de DATA. Visual Studio 2026 Debug Any CPU informó un proyecto fallido en un intento sin diagnóstico conservado. Dos recompilaciones posteriores aprobaron los cuatro proyectos, la última sin pruebas simultáneas. Diagnósticos Release x86 y x64 correctos con SQLite 3.46.1, V5 y claves foráneas activas.

DashboardCicloFinanciero usa tres entornos independientes por configuración. Abre el contexto WinForms, escribe mediante servicios con módulos abiertos y revisa etiquetas al regresar. Comprueba Cuentas, Movimientos y el informe en la edición, reabre el contexto con 700 y al terminar con cero. DashboardBotonesConModuloAbierto usa botones, confirmaciones, edición, eliminación, anulación, restricción por saldo y baja de cuenta libre. La reapertura se hizo dentro del host de pruebas. No equivale a reiniciar Windows.

| Paso | A | B | Total | Ingresos | Gastos |
|---|---:|---:|---:|---:|---:|
| Inicio | 0 | 0 | 0 | 0 | 0 |
| Ingreso | 1000 | 0 | 1000 | 1000 | 0 |
| Gasto | 800 | 0 | 800 | 1000 | 200 |
| Edición | 700 | 0 | 700 | 1000 | 300 |
| Baja de gasto | 1000 | 0 | 1000 | 1000 | 0 |
| Transferencia | 700 | 300 | 1000 | 1000 | 0 |
| Baja de transferencia | 1000 | 0 | 1000 | 1000 | 0 |
| Baja de ingreso | 0 | 0 | 0 | 0 | 0 |
