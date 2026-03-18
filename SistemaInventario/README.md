# Sistema de inventario

## Descripción
Proyecto para gestionar inventario: productos, entradas/salidas, proveedores, stock y generación de informes básicos. Implementado para ` .NET Framework 4.8`.

## Estructura de la solución
- `Inventory.sln` (solución principal)
- `SistemaInventario` — Interfaz de usuario (web, escritorio o API)
- `Application` — Casos de uso y servicios de aplicación
- `Domain` — Entidades de negocio, reglas e invariantes
- `Infrastructure` — Acceso a datos e integraciones externas
- `tests` — Pruebas unitarias e integración

## Responsabilidades por capa
- `SistemaInventario`
  - Exponer funcionalidad al usuario (UI, controladores, endpoints).
  - Validaciones básicas de entrada y mapeo a DTOs.
  - No contiene lógica de negocio; delega a `Application`.
- `Application`
  - Implementa casos de uso (por ejemplo: `RegistrarMovimiento`, `AjustarStock`, `GenerarInforme`).
  - Orquesta repositorios y servicios de `Infrastructure`.
  - Define interfaces para persistencia e infra.
- `Domain`
  - Modelos de negocio (`Producto`, `Movimiento`, `Proveedor`) y reglas críticas.
  - Validaciones complejas, objetos de valor y excepciones del dominio.
- `Infrastructure`
  - Implementaciones concretas de repositorios (EF6, ADO.NET) y mapeos.
  - Integraciones externas (servicios, ficheros, mensajería).
  - Dependencias externas y configuración de persistencia.

## Tipo de arquitectura
Arquitectura en capas (N-tier) con dirección de dependencias hacia el dominio:
`Presentation -> Application -> Domain <- Infrastructure`.
Patrones recomendados: Repository, Unit of Work, DTOs e inyección de dependencias para desacoplar implementaciones.

## Solución que aporta
- Separación de responsabilidades para facilitar mantenimiento y pruebas.
- Permite cambiar UI o persistencia sin afectar la lógica de negocio.
- Mejora la trazabilidad de reglas de inventario y la reutilización de casos de uso.
- Reduce acoplamiento y facilita la evolución del sistema.

## Requisitos y despliegue
- Requiere ` .NET Framework 4.8`.
- Base de datos recomendada: SQL Server (migraciones o scripts de inicialización).
- Configuración en `app.config`/`web.config` (cadena de conexión, settings).
- Ejecutar pruebas en la carpeta `tests` antes del despliegue.

## Pasos para ejecutar el proyecto
1. **Realizar un respaldo de la base de datos existente** (si aplica):
   - Usar herramientas como SQL Server Management Studio (SSMS) para generar un backup de la base de datos actual.
2. **Actualizar la base de datos con las migraciones existentes**:
   - Abrir la consola del Administrador de paquetes en Visual Studio.
   - Ejecutar el comando `Update-Database` para aplicar las migraciones pendientes.
3. **Configurar la cadena de conexión**:
   - Editar el archivo `web.config` o `app.config` que está en la solución `SistemaInventario`.
   - Actualizar la sección `<connectionStrings>` con los valores correctos para el servidor, base de datos, usuario y contraseña.
4. **Compilar la solución**:
   - Abrir el archivo `SistemaInventario.sln` en Visual Studio.
   - Compilar la solución para asegurarse de que no existan errores.
5. **Iniciar el proyecto**:
   - Ejecutar el proyecto desde Visual Studio (`F5`) o publicar en el servidor correspondiente.

## Notas rápidas
- Documentar interfaces y contratos entre capas.
- Mantener las reglas de negocio en `Domain`.
- Mantener dependencias externas (EF, DI) en `Infrastructure` y `Presentation`.
