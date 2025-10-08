# AutoTallerManager 🚗🔧
Sistema backend RESTful para la gestión integral de talleres automotrices. Desarrollado con ASP.NET Core 9.0 y arquitectura hexagonal.

## 📋 Descripción del Proyecto
- AutoTallerManager es una API completa para gestionar todas las operaciones de un taller mecánico moderno:
- Gestión de Clientes y Vehículos
- Órdenes de Servicio
- Control de Inventario de repuestos
- Facturación Automática
- Seguimiento de Estados de reparaciones

## 🏗️ Arquitectura
- El proyecto sigue el patrón de arquitectura hexagonal con 4 capas:
    - AutoTallerManager/
        ├── 📁 Domain/          # Entidades y lógica de negocio
        ├── 📁 Application/     # Casos de uso y DTOs
        ├── 📁 Infrastructure/  # Persistencia y servicios externos
        └── 📁 API/            # Controladores y configuración

## 🚀 Tecnologías Utilizadas
- ASP.NET Core 9.0
- Entity Framework Core
- Base de Datos en Memoria (para desarrollo)
- Swagger/OpenAPI para documentación
- Repository Pattern + Unit of Work

## 📦 Requisitos Previos
- .NET 9.0 SDK
- Git
- Visual Studio 2022 o VS Code (opcional)

# 🛠️ Instalación y Ejecución:

## 1. Clonar el Repositorio
    - git clone https://github.com/andresn1906/proyectoprueba.git
    - cd proyectoprueba

## 2. Restaurar Dependencias:
    - dotnet restore

## 3. Compilar el Proyecto:
    - dotnet build

## 4. Ejecutar la Aplicación:
    - dotnet run --project src/AutoTallerManager.API/

## 5. Acceder a la API:
- La aplicación estará disponible en:
- API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger

# 🔧 Configuración:

## Cambiar Puerto (si está ocupado):
    - dotnet run --project src/AutoTallerManager.API/ --urls="http://localhost:5001"

## Base de Datos:
- Por defecto usa base de datos en memoria (ideal para desarrollo). Para producción, configura una base de datos real en appsettings.json.

# 📡 Endpoints Principales

## Clientes
GET /api/clientes - Listar todos los clientes
POST /api/clientes - Crear nuevo cliente
GET /api/clientes/{id} - Obtener cliente por ID
PUT /api/clientes/{id} - Actualizar cliente
DELETE /api/clientes/{id} - Eliminar cliente

## Vehículos
GET /api/vehiculos - Listar todos los vehículos
POST /api/vehiculos - Crear nuevo vehículo

## Órdenes de Servicio
GET /api/ordenesservicio - Listar órdenes
POST /api/ordenesservicio - Crear nueva orden
PUT /api/ordenesservicio/{id} - Actualizar orden
POST /api/ordenesservicio/{id}/generar-factura - Generar factura

## 🧪 Probar la API

### Usando Swagger
    - Ve a http://localhost:5000/swagger
    - Expande cualquier endpoint
    - Haz clic en "Try it out"
    - Completa los datos y ejecuta

### Usando curl:
Crear clientew:
curl -X POST "http://localhost:5000/api/clientes" \
    -H "Content-Type: application/json" \
    -d '{"nombre": "Juan Pérez", "telefono": "123456789", "email": "juan@taller.com"}'
Listar clientes:
    curl http://localhost:5000/api/clientes

## 🗂️ Estructura de Entidades
- Cliente: Propietario de vehículos
- Vehículo: Asociado a un cliente
- OrdenServicio: Trabajo solicitado en un vehículo
- Repuesto: Piezas de inventario
- Factura: Documento generado al cerrar una orden

## 🔒 Características de Seguridad
- Validaciones de datos de entrada
- Manejo centralizado de excepciones
- Preparado para JWT (pendiente de implementación)

## 🚧 Próximas Características
- Autenticación JWT
- Roles de usuario (Admin, Mecánico, Recepcionista)
- Base de datos PostgreSQL
- Docker containerización
- Rate limiting
- Logs y auditoría

# 🐛 Solución de Problemas:

## Puerto ya en uso:
Encontrar proceso bloqueando puerto:
    netstat -ano | findstr :5000

Detener proceso:
    taskkill /PID [NUMERO_PID] /F

Usar puerto diferente:
    dotnet run --project src/AutoTallerManager.API/ --urls="http://localhost:5001"

## Error de compilación:
Limpiar y reconstruir:
    dotnet clean
    dotnet build

## 🤝 Contribución:
1.- Fork el proyecto
2.- Crea una rama para tu feature (git checkout -b feature/AmazingFeature)
3.- Commit tus cambios (git commit -m 'Add some AmazingFeature')
4.- Push a la rama (git push origin feature/AmazingFeature)
5.- Abre un Pull Request

## 📄 Licencia
Este proyecto está bajo la Licencia MIT - ver el archivo LICENSE para detalles.

## 👥 Autores
Andrés Suárez Niño - andresn1906
