# FINANCE · Cierre técnico del día 3

## Cierre consolidado · 12 de diciembre de 2026

El titular autorizó el cierre técnico y administrativo del día 3, incluida la [intervención extraordinaria del CRUD](11-CorreccionCRUD.md). El resultado vigente corresponde a SQLite V3. Se cotejaron los cuatro TRX finales con los del primer cierre por configuración. Cada uno conserva los 94 casos anteriores y añade 27. Las 484 ejecuciones finalizaron aprobadas, sin fallos ni omisiones.

La matriz de 94 casos y el inventario que siguen documentan la primera etapa en V2. Las pruebas de V3 incluyen migraciones y reversión con bases sintéticas, concurrencia y rectificación desde la grilla. Las comprobaciones manuales indicadas más adelante siguen pendientes.

## Objetivo y punto de partida

Ofrecer al titular autenticado un recorrido desde el registro de una cuenta hasta la consulta de sus movimientos y transferencias. La base de trabajo fue el commit 36fd6cbbe773331488e1bb979e0035dcbec53319 del día 2. Había dos proyectos modificados y 26 archivos locales, incluidos diez servicios y validadores vacíos. Se conservaron los contratos y el esquema v2.

## Inventario del trabajo

| Área | Archivos y cambios |
|---|---|
| CORE | En Models, Interfaces, Validators y Services se integran Cuenta, Categoria, MetodoPago, Movimiento y Transferencia. Para cada entidad se usan el modelo, I…Repository, …Validator y …Service. Se completaron las diez plantillas y se ajustó Models/Movimiento.cs. Se conservan Helpers/ConversorMonetario.cs y las inclusiones del proyecto GastosPersonales.CORE.csproj. |
| DATA | Se conservan GastosPersonales.DATA.csproj y los cinco archivos Repositories/…Repository.cs del estudiante. Se reforzaron las ediciones de Cuenta, Categoria y MetodoPago. Movimiento y Transferencia conservan la escritura transaccional. |
| Presentación | Nuevo Forms/FrmFinanzas.cs. Se modificaron ContextoAplicacion.cs, Forms/FrmPrincipal.cs, Forms/FrmPrincipal.Designer.cs y GASTOS PERSONALES.csproj. |
| TESTS | Nuevos UnitTests/PrecisionTests.cs e IntegrationTests/OperacionesDia3Tests.cs. Se amplió IntegrationTests/NavegacionTests.cs. |
| Documentación | README.md, CHANGELOG.md, documentos 01, 02, 03, 04, 07 y 08 de docs y este nuevo informe. |

## Decisiones y correcciones

1. El contexto exige sesión para abrir los cinco módulos. Un formulario modal configura los controles según la opción elegida. Al cerrarlo se regresa al mismo principal. Los importes y saldos proceden de la base de la sesión.
2. CORE valida importes positivos, saldo inicial no negativo, titular y campos requeridos. El formulario acepta soles y DATA escribe céntimos enteros. El filtro de categorías depende del tipo de movimiento. Los selectores recuperan su opción por identificador para evitar ambigüedades por etiqueta.
3. El selector de fecha puede conservar la hora. Comparar esa hora con la medianoche de hoy rechazaba fechas de hoy. Movimiento conserva solo la fecha contable, sin truncar los campos de auditoría UTC.
4. Una baja entre la consulta y la edición podía permitir cambiar una fila ya inactiva. El UPDATE comprueba también el estado. Se mantienen la baja lógica y el historial.
5. La autorización de gastos y transferencias depende del saldo leído dentro de la transacción. Dos gastos de S/ 70 contra S/ 100 solo pueden dejar uno confirmado. Si la vista pierde precisión por desbordamiento intermedio después de insertar, la excepción impide confirmar y se comprueba que el movimiento desaparece.
6. La interfaz distingue los errores de entrada de una consulta fallida después de guardar. En este último caso se recomienda actualizar antes de volver a intentar.

## Compilación y evidencias

Los cuatro proyectos se recompilaron con MSBuild de Visual Studio 2026 para .NET Framework 4.8. Se generó también el ejecutable de diagnóstico por arquitectura para la navegación. Los TRX se conservan localmente en TestResults.

| Configuración | Compilación | Aprobadas | Fallidas | Omitidas | TRX |
|---|---|---:|---:|---:|---|
| Debug x86 | Correcta | 94 | 0 | 0 | final-dia3-Debug-x86.trx |
| Debug x64 | Correcta | 94 | 0 | 0 | final-dia3-Debug-x64.trx |
| Release x86 | Correcta | 94 | 0 | 0 | final-dia3-Release-x86.trx |
| Release x64 | Correcta | 94 | 0 | 0 | final-dia3-Release-x64.trx |

Se cotejaron los nombres con los TRX verificado-dia2 de cada configuración. Se conservaron los 80 casos anteriores y se añadieron 14. Las 376 ejecuciones corresponden a 94 casos distintos.

Incidencia de compilación. En la ronda final, MSBuild devolvió MSB3491 al escribir GastosPersonales.DATA.csproj.CoreCompileInputs.cache en obj/Release. Se recompiló Release x64 con /p:IntermediateOutputPath=obj/Release/x64/ en ambas invocaciones de MSBuild, sin editar proyectos. El motivo del bloqueo del archivo original no se pudo atribuir a un proceso concreto.

La batería utiliza datos sintéticos. El recorrido STA abre los cinco módulos desde Principal y verifica el enlace de sus grillas. Los casos de escritura financiera operan a través de servicios y repositorios. No se comprobó cada acción con el ratón. Véanse [pruebas](07-Pruebas.md) y [guía](08-GuiaDeAcceso.md).

## Comprobación manual pendiente

En un perfil de Windows desechable sin datos reales, registra un titular de prueba. Crea dos cuentas con S/ 100 y S/ 0. Registra un ingreso de S/ 12,34 y un gasto de S/ 2,33 en la primera. Transfiere S/ 10 a la segunda. Deben quedar S/ 100,01 y S/ 10,00. Prueba un gasto de S/ 101 desde la primera y verifica que el historial siga intacto. Combina filtros, cambia un nombre, desactiva una referencia y comprueba el historial al volver a entrar.

Revisa desplazamiento, foco, contraste y escala de pantalla en los cinco módulos y abre Principal en el diseñador. FrmFinanzas construye sus controles al ejecutar, por lo que el constructor de diseño no ofrece una previsualización completa.

## Límites y decisiones para la siguiente etapa

- La restricción contra altas retroactivas sigue vigente. V3 reconstruye saldos para las rectificaciones y anulaciones.
- Resuelto en la ampliación V3. Se exige saldo cero para bajas nuevas, se admite reactivación y se incorporan rectificación y anulación auditadas.
- El historial se filtra en memoria y las consultas son síncronas. Medir con volúmenes mayores antes de decidir sobre paginación. Las pruebas concurrentes cubren escenarios concretos, sin garantizar todos los órdenes ni simular bloqueos prolongados.
- Antes del panel del día 4 definir cómo presentar cuentas inactivas y conciliar el total con la vista. No se han implementado panel financiero, suscripciones, créditos ni reportes.

El cierre comprende el registro del trabajo del día 3 en la rama master. El desarrollo del día 4 queda fuera de esta entrega.
