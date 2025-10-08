# AutoTallerManager 🚗🔧

Sistema de gestión integral para talleres automotrices desarrollado en ASP.NET Core con arquitectura hexagonal.

## Características Principales

### 🏗️ Arquitectura
- **Arquitectura Hexagonal** (Ports & Adapters)
- **Clean Architecture** con 4 capas bien definidas
- **Patrón Repository** y **Unit of Work**
- **Separación clara** de responsabilidades

### 🔐 Seguridad
- **Autenticación JWT** con roles
- **Autorización basada en políticas**
- **Rate Limiting** para protección contra abusos
- **Hash de contraseñas** con BCrypt

### 📊 Gestión Completa
- **Clientes y Vehículos** - Registro y seguimiento
- **Órdenes de Servicio** - Creación y seguimiento
- **Inventario de Repuestos** - Control de stock
- **Facturación** - Generación automática
- **Auditoría** - Trazabilidad completa

## Tecnologías Utilizadas

- **ASP.NET Core 9.0** - Framework principal
- **Entity Framework Core** - ORM y migraciones
- **MySQL** - Base de datos principal
- **AutoMapper** - Mapeo objeto-objeto
- **JWT** - Autenticación
- **Swagger/OpenAPI** - Documentación
- **xUnit** - Testing

## Estructura del Proyecto:
AutoTallerManager/
├── src/
│ ├── AutoTallerManager.API/ # Capa de Presentación
│ ├── AutoTallerManager.Application/ # Casos de Uso y DTOs
│ ├── AutoTallerManager.Domain/ # Entidades y Lógica de Negocio
│ └── AutoTallerManager.Infrastructure/ # Persistencia y Servicios Externos
├── tests/
│ ├── AutoTallerManager.UnitTests/ # Pruebas unitarias
│ └── AutoTallerManager.IntegrationTests/ # Pruebas de integración
└── docs/ # Documentación


## Entidades del Dominio

### Cliente
- Información personal (nombre, teléfono, correo)
- Múltiples vehículos asociados

### Vehículo
- Datos técnicos (marca, modelo, año, VIN)
- Relación con cliente
- Historial de servicios

### OrdenServicio
- Tipos de servicio (mantenimiento, reparación, diagnóstico)
- Asignación de mecánico
- Estados (Pendiente, EnProceso, Completada, Cancelada)
- Detalles de repuestos utilizados

### Repuesto
- Control de inventario
- Precios y stock
- Códigos únicos

### Usuario
- Roles (Admin, Mecánico, Recepcionista)
- Autenticación y autorización

### Factura
- Generación automática
- Cálculo de totales
- Vinculación con órdenes

### Auditoria
- Trazabilidad de operaciones
- Registro de cambios

## Instalación y Configuración

### Prerrequisitos
- .NET 9.0 SDK
- MySQL Server 8.0+
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar el repositorio**
    bash
    git clone https://github.com/andresn1906/AutoTallerManager.git
    cd AutoTallerManager
    

2. **Configurar la base de datos**
    # Actualizar connection string en appsettings.json
    "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AutoTallerManager;Uid=root;Pwd=tu_password;"
    }
    
3. **Aplicar migraciones**
    cd src/AutoTallerManager.Infrastructure
    dotnet ef database update

4. **Ejecutar la aplicación**
    cd ../AutoTallerManager.API
    dotnet run

5. **Acceder a la aplicación**
    - API: https://localhost:7000
    - 
    Swagger: https://localhost:7000/swagger

## Uso de la API
### Autenticación
1. **Registrar usuario administrador**
POST /api/auth/register
{
  "nombre": "Administrador",
  "correo": "admin@taller.com",
  "password": "Admin123!",
  "rol": "Admin"
}

2. **Login**
POST /api/auth/login
{
  "correo": "admin@taller.com",
  "password": "Admin123!"
}

3. **Usar token en requests**
Authorization: Bearer {token}

## Roles y Permisos
**Admin**
    - Acceso total al sistema
    - Gestión de usuarios
    - Configuración general
    - Reportes y auditoría

**Mecánico**
    - Ver y actualizar órdenes de servicio
    - Registrar trabajo realizado
    - Generar facturas
    - Consultar inventario

**Recepcionista**
    - Crear órdenes de servicio
    - Registrar clientes y vehículos
    - Consultar información básica
    - Agendar citas

## Configuración de Rate Limiting
{
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "StackBlockedRequests": false,
    "GeneralRules": [
      {
        "Endpoint": "POST:/api/ordenesservicio",
        "Period": "1m",
        "Limit": 10
      },
      {
        "Endpoint": "*",
        "Period": "1m", 
        "Limit": 60
      }
    ]
  }
}

## Migraciones de Base de Datos

### Crear nueva migración
dotnet ef migrations add NombreMigracion --project src/AutoTallerManager.Infrastructure

### Aplicar migraciones
dotnet ef database update --project src/AutoTallerManager.Infrastructure

## Contribución
1. Fork el proyecto
2. Crear una rama para tu feature (git checkout -b feature/AmazingFeature)
3. Commit tus cambios (git commit -m 'Add some AmazingFeature')
4. Push a la rama (git push origin feature/AmazingFeature)
5. Abrir un Pull Request

## Licencia
Distribuido bajo la licencia MIT. Ver LICENSE para más información.

## Autor

Andrés Suárez Niño

## Link del Proyecto: 
https://github.com/andresn1906/AutoTallerManager