# SalonBelleza

Sistema web para la administración de un salón de belleza.

## Descripción

SalonBelleza permite administrar clientes, colaboradores, servicios, citas, recordatorios, productos, inventario, ventas, detalles de venta, pagos y usuarios.

## Funcionalidades principales

- Inicio y cierre de sesión.
- Contraseñas protegidas mediante hash.
- Control de acceso por roles.
- Mantenimiento de usuarios y asignación de roles.
- Mantenimiento de clientes y colaboradores.
- Mantenimiento de servicios.
- Registro y consulta de citas.
- Módulo de mis citas para clientes.
- Registro de recordatorios.
- Mantenimiento de productos.
- Control de movimientos de inventario.
- Registro de ventas y sus detalles.
- Registro de pagos y actualización del estado de las ventas.

## Roles

### Administrador

Tiene acceso a todos los módulos del sistema.

### Recepción

Administra clientes, citas, recordatorios, ventas y pagos.

### Colaborador

Consulta servicios y gestiona clientes, citas y recordatorios según los permisos definidos.

### Cliente

Consulta servicios y administra únicamente sus propias citas.

## Tecnologías utilizadas

- C#.
- ASP.NET Core MVC.
- Entity Framework Core.
- LINQ.
- SQL Server.
- Razor Views.
- HTML, CSS y Bootstrap.
- Visual Studio 2026.

## Requisitos para ejecutar el proyecto

- Visual Studio 2026.
- SDK de .NET utilizado por el proyecto.
- SQL Server.
- SQL Server Management Studio.
- Herramienta `dotnet-ef` para trabajar con migraciones.

## Configuración de la base de datos

1. Abrir el proyecto en Visual Studio.
2. Revisar la cadena de conexión en `appsettings.json`.
3. Confirmar que el nombre de la instancia de SQL Server coincida con la computadora.
4. Abrir una terminal en la carpeta del proyecto.
5. Ejecutar:

```powershell
dotnet restore
dotnet ef database update
```

## Ejecución

Desde la carpeta principal del proyecto ejecutar:

```powershell
dotnet build
dotnet run
```

Luego abrir en el navegador la dirección mostrada por la consola, por ejemplo:

```text
https://localhost:7188
```

## Estructura del proyecto

```text
SalonBelleza
├── Controllers
├── Data
├── Filtros
├── Migrations
├── Models
├── Services
├── Views
├── wwwroot
├── Program.cs
├── appsettings.json
├── SalonBelleza.csproj
└── README.md
```

## Base de datos

La base de datos contiene las siguientes tablas principales:

- Clientes.
- Empleados.
- Servicios.
- Citas.
- Productos.
- Ventas.
- DetallesVenta.
- Pagos.
- MovimientosInventario.
- Recordatorios.
- Usuarios.
- Roles.
- HistorialAccesos.

## Consideraciones de seguridad

No se deben publicar contraseñas reales ni información sensible dentro del repositorio. Las cuentas iniciales deben utilizarse únicamente para pruebas y sus contraseñas deben cambiarse antes de un uso real.

## Repositorio

https://github.com/Joshelyn-Rodriguez/SalonBellezaProyectoFinal

## Autoras

Joshelyn Adriana Rodríguez Chacón  
Ashley Pamela Elizondo Brenes

Proyecto final del curso de Lenguajes Avanzados.

