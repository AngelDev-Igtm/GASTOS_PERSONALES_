# Análisis del proyecto

## Introducción

GASTOS PERSONALES es una aplicación de escritorio para registrar operaciones en PEN y consultar su efecto sobre efectivo, gasto y deuda. El día 1 establece el modelo financiero que utilizarán las futuras pantallas.

## Problema y justificación

Un abono en una cuenta puede ser sueldo, dinero trasladado desde otra cuenta o capital de un préstamo. Clasificar los tres como ingresos infla el resultado del período. Registrar por separado el cargo de una suscripción y su pago también puede duplicar un gasto. Una base local con reglas comunes permite reconstruir el saldo y explicar de dónde proviene cada variación.

## Objetivo general y público

Desarrollar una aplicación de escritorio para una persona que administra sus finanzas en soles peruanos. El usuario debe poder consultar cuánto tiene, cuánto debe y cuánto ha gastado a partir de sus operaciones.

## Objetivos específicos

- Mantener cuentas y categorías consistentes.
- Relacionar los pagos con sus obligaciones y distinguir capital, intereses y costos.
- Calcular saldos y flujos reproducibles.
- Poder recrear y verificar el esquema sin recurrir a datos del usuario.

## Alcance del día 1

Solución de cuatro proyectos, formulario inicial, esquema relacional, catálogos, migración, pruebas sintéticas y documentación. Los beneficios esperados son reducir la doble contabilización y detectar regresiones antes de trabajar con información real.

## Limitaciones

Uso individual y local en Windows, con PEN como moneda prevista. El titular ya puede registrarse, entrar y salir. Puede administrar catálogos y cuentas, registrar movimientos y transferencias y consultar saldos. La corrección extraordinaria permite revisar errores de captura, rectificar con evidencia y anular sin borrar operaciones. Puede planificar límites mensuales, registrar pagos de servicios y deuda, consultar indicadores y filtrar reportes.

## Perfil del usuario

Una persona que administra sus propias cuentas en Windows y necesita conciliar operaciones por fecha, categoría y método de pago. El diseño considera un titular local, interfaz en español y configuración inicial de tema oscuro.

## Viabilidad técnica y tecnologías

La solución WinForms y las bibliotecas C# compilaron para .NET Framework 4.8 con MSBuild 18.11. System.Data.SQLite.Core 1.0.119.0 permite ejecutar el modelo local sin administrar un servidor. En TESTS, MSTest 4.0.2 verificó SQLite 3.46.1 con 17 casos por arquitectura. El día 2 amplía la evidencia al ejecutable WinForms y al recorrido de sesión con SQLite temporal. [Resultados y alcance](07-Pruebas.md)

## Riesgo de una corrección

Un cambio de cuenta o fecha puede dejar sin fondos una salida posterior aunque el saldo de hoy sea suficiente. La aplicación reproduce cada cuenta afectada antes de confirmar. Para datos anteriores a la secuencia V3 puede rechazar correcciones que no consiga demostrar seguras. Cada pago de servicio se corrige desde su contrato para mantener el historial y el vencimiento sincronizados.

## Cronograma

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Implementado |
| 3 | Gestión de cuentas y movimientos desde la interfaz | Implementado, revisión visual pendiente |
| 4 | Inicio, presupuestos, suscripciones, préstamos recibidos e informes | Implementado, revisión visual pendiente |
| 5 | Ampliación de pruebas, documentación y publicación | Planificado |
