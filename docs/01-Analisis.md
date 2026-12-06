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

Uso individual y local en Windows, con PEN como moneda prevista. La interfaz operativa, la autenticación, la conexión productiva y los reportes siguen pendientes. Las pruebas actuales verifican el modelo y el proveedor en el proceso de pruebas.

## Perfil del usuario

Una persona que administra sus propias cuentas en Windows y necesita conciliar operaciones por fecha, categoría y método de pago. El diseño considera un titular local, interfaz en español y configuración inicial de tema oscuro.

## Viabilidad técnica y tecnologías

La solución WinForms y las bibliotecas C# compilaron para .NET Framework 4.8 con MSBuild 18.11. System.Data.SQLite.Core 1.0.119.0 permite ejecutar el modelo local sin administrar un servidor. En TESTS, MSTest 4.0.2 verificó SQLite 3.46.1 con 17 casos por arquitectura. Esta evidencia valida la base técnica para continuar: falta abrir una conexión desde WinForms y confirmar directamente la compilación en Visual Studio 2022. [Resultados y alcance](07-Pruebas.md)

## Cronograma

| Día | Trabajo previsto | Estado |
|---|---|---|
| 1 | Análisis, diseño, configuración y base de datos | Implementado y probado en el entorno de cierre |
| 2 | Conexión SQLite desde la aplicación y autenticación | Planificado |
| 3 | Gestión de cuentas y movimientos desde la interfaz | Planificado |
| 4 | Panel de saldos, suscripciones, créditos y reportes según avance | Planificado |
| 5 | Ampliación de pruebas, documentación y publicación | Planificado |
