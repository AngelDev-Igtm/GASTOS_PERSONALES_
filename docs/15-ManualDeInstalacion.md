# FINANCE · Instalación y recuperación local

## Destino de esta candidata

Carpetas locales bajo `GASTOS PERSONALES/bin/AceptacionDia5-03/`. Son salidas Release reproducibles para revisión. No se ha creado instalador, etiqueta, paquete público ni versión oficial. No se requiere Visual Studio para ejecutar el binario.

| Entorno | Carpeta | SHA-256 de GASTOS PERSONALES.exe |
|---|---|---|
| Windows con proceso de 32 bits | x86 | `74A9375A5A0875EC664F10D61C0901D017FF854EF37EA8E378AE7CA0BDC7050E` |
| Windows de 64 bits | x64 | `50D29C608D05AA7007AEC21EBD3CBE2653A5F6C5FE9368A26133EF4269F3FFCE` |

Requiere Windows con .NET Framework 4.8 y permisos de escritura locales para el perfil. Para compilar desde fuente consulta [README](../README.md). La verificación se hizo en el equipo de desarrollo con el proveedor ya restaurado. Queda pendiente otro equipo sin herramientas de desarrollo y una instalación nativa de Windows de 32 bits.

1. Usa un perfil de Windows de ensayo sin datos de FINANCE. El proceso normal busca automáticamente la base del perfil. Una carpeta nueva para el ejecutable por sí sola **no aísla los datos**.
2. Copia íntegra la carpeta de la arquitectura elegida a una ubicación privada local. Conserva `GASTOS PERSONALES.exe`, su archivo `.exe.config`, las bibliotecas `GastosPersonales.CORE.dll`, `GastosPersonales.DATA.dll`, `System.Data.SQLite.dll` y el subdirectorio de arquitectura con `SQLite.Interop.dll`. El esquema, las migraciones, la semilla y los recursos están incorporados en los ensamblados.
3. Para verificar el ejecutable sin abrir el perfil normal, ejecuta desde esa carpeta el siguiente diagnóstico. Crea una base temporal de nombre aleatorio y verifica el icono, el alta sintética, la reapertura y el acceso. La salida debe indicar la arquitectura elegida, versión 5 y claves foráneas activas. No omitas el argumento.

```powershell
$ejecutable = Join-Path (Get-Location) 'GASTOS PERSONALES.exe'
$proceso = Start-Process -FilePath $ejecutable -ArgumentList '--diagnostico-candidato' -WindowStyle Hidden -Wait -PassThru
if ($proceso.ExitCode -ne 0) { throw 'No superó el diagnóstico. No abrir datos reales.' }
```

4. Abre Probar-FINANCE.cmd y comprueba PRUEBAS en el título. Nunca abras directamente el ejecutable durante el ensayo.
5. Para retirar los ejecutables de revisión basta con cerrar FINANCE y separar la carpeta de programa. No elimines directorios de datos ni copias. No abras una V5 con un ejecutable anterior.

## Crear y comprobar un respaldo

1. Cierra las otras instancias y las herramientas externas. Inicia sesión, abre **Configuración** y escribe la contraseña actual.
2. Elige **Crear respaldo**. Selecciona un archivo `.db` nuevo en una carpeta privada de un disco local fijo con permisos de Windows. Evita carpetas públicas o sincronizadas. La aplicación rechaza rutas relativas, vínculos detectados, destinos existentes y el archivo activo.
3. Espera el aviso de finalización. La aplicación obtiene una copia de páginas de SQLite, valida el catálogo, integridad, referencias y controles financieros y publica el archivo solo si se completan. El nombre original no se sobrescribe.
4. Conserva la clave que tenía la cuenta al crear cada respaldo en un lugar protegido y separado. Una copia previa a un cambio de clave necesita esa clave anterior para restaurarse. No compartas el archivo ni su contenido en una incidencia.

## Restaurar un respaldo propio

La restauración reemplaza el conjunto completo de datos. No combina operaciones. Solo admite una base compatible, con el mismo titular activo y credenciales comprobables. Exige acceso a una instalación que pueda iniciar sesión. No es una herramienta de reparación sin autenticación.

1. Realiza una copia independiente del estado actual. Verifica el espacio para la copia temporal, los posibles respaldos intermedios, el journal y la copia preventiva. Se admiten archivos de 100 bytes a 2 GiB por esta vía. Conserva el original.
2. Escribe la contraseña actual y, si era distinta, la de la copia. Pulsa **Restaurar respaldo**, selecciona el archivo y lee la advertencia. Rechaza un archivo de procedencia incierta aunque tenga extensión correcta.
3. La aplicación trabaja en un directorio temporal único. Rechaza auxiliares junto al origen, catálogos incompatibles, datos dañados y credenciales inválidas. Las versiones anteriores deben satisfacer las condiciones del [inicializador](05-BaseDeDatos.md#ampliación-v5). La restauración V4 y V5 se ensayó con datos sintéticos. Para V1 a V3 hay pruebas de migración, no una restauración integral por el selector de archivos de cada versión.
4. Bajo exclusión se comprueba otra vez el titular, se preserva la contraseña vigente y se crea una copia automática preventiva de la base actual. Luego se copian las páginas y se verifica el resultado. Si termina correctamente se cierra la sesión. Entra con la clave vigente y reconcilia saldos, deuda, operaciones, vencimientos y reportes.
5. Si falla la comprobación posterior se intenta recuperar y verificar la copia preventiva. Si la recuperación no se confirma, cierra todas las instancias, conserva la base, los auxiliares y los respaldos sin manipular y solicita una revisión autorizada. Una prueba con excepción simulada no cubre pérdida física del disco o corte de energía en todas las fases.

## Seguridad y límites de confianza

- PBKDF2-HMAC-SHA256 utiliza 600.000 iteraciones para altas y cambios, salt aleatorio de 16 bytes y salida de 32. Se rechazan verificadores incompatibles y valores fuera del intervalo de 600.000 a 2.000.000. La referencia de coste es la [guía de contraseñas de OWASP](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html). La aplicación no puede recuperar la clave original.
- La autenticación protege la aplicación. **SQLite y sus respaldos no tienen cifrado de archivo**. Los importes, textos, auditorías y verificadores quedan disponibles para quien pueda leerlos. Las nuevas bases y copias publicadas usan una ACL protegida para el usuario de Windows. No se cambiaron permisos de bases preexistentes. El directorio, los auxiliares y el material temporal también requieren un perfil privado. Se recomienda cifrado de volumen administrado por el propietario, bloqueo de sesión y evaluar la recuperabilidad de las claves del dispositivo.
- Usuarios privilegiados, procesos bajo la misma cuenta, sustitución concurrente de rutas y enlaces físicos quedan fuera de la protección completa de estas comprobaciones. La copia no lleva firma de autenticidad. No existe revocación central de sesiones de otras instancias. Los formularios ocultan y vacían campos, sin garantizar el borrado de cadenas de la memoria administrada.
- Las consultas de usuario emplean parámetros. Los identificadores dinámicos inspeccionados proceden de opciones internas. Los avisos separan errores de validación y fallos de almacenamiento. Los TRX pueden registrar rutas y detalles internos y permanecen privados.
- El proveedor [System.Data.SQLite.Core 1.0.119](https://www.nuget.org/packages/System.Data.SQLite.Core/1.0.119) cargó SQLite 3.46.1. El registro [de incidencias de SQLite](https://sqlite.org/cves.html) sitúa la corrección de CVE-2025-29087 en 3.49.1. La revisión no encontró uso de `concat_ws` en las consultas del proyecto. El motor sigue siendo anterior a esa corrección y abrir bases externas añade superficie de riesgo. Revisar la [guía sobre archivos no confiables](https://sqlite.org/security.html) y evaluar actualización con regresiones antes de distribuir.
- [MSTest 4.0.2](https://www.nuget.org/packages/MSTest/4.0.2) pertenece a TESTS. La revisión de versiones y avisos públicos no equivale a un análisis exhaustivo de paquetes transitivos o del equipo de destino. No se instalaron dependencias ni se modificó la criptografía del formato.

## Aceptación manual con datos ficticios

Dentro de la carpeta x64 o x86 abre **Probar-FINANCE.cmd**. La orden equivalente en PowerShell es `& '.\GASTOS PERSONALES.exe' --pruebas`. Sin argumentos el programa abre el perfil normal y puede migrarlo.

La base persistente de ensayo es `%LOCALAPPDATA%\FINANCE-Pruebas-V5\Data\sintetica.db`. Usa solo copias ficticias dentro de `%LOCALAPPDATA%\FINANCE-Pruebas-V5\Backups`. No importes archivos reales. Ambas arquitecturas comparten el perfil de ensayo. La segunda apertura simultánea debe rechazarse. Cierra una antes de probar la otra.

- [ ] Registra un usuario de ensayo, cierra sesión, vuelve a entrar y abre todos los módulos. Comprueba los botones, la cancelación y la escala de pantalla.
- [ ] Crea dos cuentas a cero. En A ingresa 100 y gasta 20. Transfiere 30 de A a B. Espera A = 50, B = 30, total = 80. Comprueba Inicio y Reportes. Edita el gasto a 25 y verifica el total de 75.
- [ ] Comprueba categorías y métodos, filtros, presupuesto de la categoría de gasto, pagos de suscripción sin duplicar período y abonos parciales de préstamo. Verifica las bajas permitidas y el rechazo de operaciones con dependencias.
- [ ] En Configuración crea una copia, cambia un importe y restaura. Comprueba la copia preventiva, el cierre de sesión y la recuperación del saldo anterior al volver a entrar. Cambia la contraseña y crea otra copia. Reabre en la otra arquitectura.
- [ ] Anota versión, escala, acción, valor esperado y observado. Mantén la revisión de seguridad separada.

## Recuperación antes de iniciar sesión

Si la base está vacía o se confirma corrupción y no hay auxiliares, el arranque puede ofrecer recuperación. Se necesita el último respaldo manual V5 acreditado, el comprobante local .recuperacion protegido por DPAPI, el mismo perfil de Windows y la misma ruta. El cambio de contraseña revoca la acreditación. No sirve para recuperar una clave olvidada.

Selecciona esa copia e introduce usuario y contraseña. Se verifica la huella SHA-256 antes de abrir la copia, se valida el esquema y se comprueban las credenciales. Se conserva el archivo dañado con sufijo .original-… y se exige volver a iniciar sesión. Se pierden las operaciones posteriores a la copia. Si falla la verificación posterior se intenta revertir el reemplazo. Ante fallo de disco, pérdida de comprobante o reversión incierta conserva todos los archivos y solicita revisión. La protección del comprobante no cifra los datos ni las copias. No provoques daños en archivos reales.

### Revisión DAS-03 a DAS-06

Usa Probar-FINANCE.cmd de AceptacionDia5-03. El perfil sintético persiste entre versiones. Si contiene operaciones anteriores, anota primero los totales o usa otro perfil de Windows de ensayo. Usa el mes actual y compara los incrementos del [escenario financiero](14-PruebasFinales.md) al guardar, cerrar, pulsar Inicio y reabrir.
