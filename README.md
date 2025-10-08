# AutoTallerManager

Sistema backend RESTful para la gestión integral de talleres automotrices.

## Características

- Gestión de clientes y vehículos
- Control de órdenes de servicio
- Inventario de repuestos
- Facturación automática
- Autenticación JWT con roles
- Rate limiting
- Paginación y filtrado

## Stack Tecnológico

- ASP.NET Core 8.0
- Entity Framework Core
- MySQL
- AutoMapper
- JWT Bearer Authentication
- Swagger/OpenAPI

## Herramientas:

- dotnet tool install --global dotnet-ef
#### O si ya está instalada, actualízala
- dotnet tool update --global dotnet-ef
- .NET 8.0

## Estructura del Proyecto
    AutoTallerManager/
    ├── src/
    │ ├── AutoTallerManager.API/ # Capa de presentación
    │ ├── AutoTallerManager.Application/ # Casos de uso y DTOs
    │ ├── AutoTallerManager.Domain/ # Entidades y lógica de negocio
    │ └── AutoTallerManager.Infrastructure/ # Persistencia y servicios externos
    └── tests/ # Proyectos de testing