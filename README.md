# Million Real Estate API

API REST para gestión de propiedades inmobiliarias desarrollada con .NET 8, MongoDB y Clean Architecture.

## 🏗️ Arquitectura

El proyecto sigue los principios de Clean Architecture con las siguientes capas:

- **Million.Domain**: Entidades de dominio y reglas de negocio
- **Million.Application**: Casos de uso, DTOs, interfaces y lógica de aplicación (CQRS con MediatR)
- **Million.Infrastructure**: Implementaciones de persistencia, servicios externos y MongoDB
- **Million.Api**: Capa de presentación con controladores REST
- **Million.Tests**: Pruebas unitarias

## 🚀 Tecnologías

- **.NET 8**: Framework principal
- **MongoDB 7.0**: Base de datos NoSQL
- **MediatR**: Patrón CQRS y mediador
- **FluentResults**: Manejo de resultados y errores
- **FluentValidation**: Validación de datos
- **Mapster**: Mapeo de objetos
- **JWT**: Autenticación y autorización
- **Swagger/OpenAPI**: Documentación de la API

## 📋 Prerequisites

Antes de ejecutar el proyecto, asegúrate de tener instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/get-started) y Docker Compose
- [Git](https://git-scm.com/)

## 🔧 Instalación y Configuración

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd Million.RealEstate
```

### 2. Iniciar la base de datos MongoDB

Primero debes iniciar MongoDB y Mongo Express usando Docker Compose:

```bash
cd docker
docker-compose up -d
```

Esto iniciará:
- **MongoDB**: Puerto 27017
- **Mongo Express**: Puerto 8081 (interfaz web para MongoDB)

Verifica que los contenedores estén ejecutándose:

```bash
docker-compose ps
```

### 3. Ejecutar la API

Navega al proyecto de la API y ejecútala:

```bash
cd ../src/Million.Api
dotnet restore
dotnet run
```

La API se ejecutará en: **http://localhost:5233**

## 📊 Acceso a los servicios

### API REST
- **URL**: http://localhost:5233
- **Swagger UI**: http://localhost:5233/swagger

### MongoDB
- **Host**: localhost
- **Puerto**: 27017
- **Usuario**: admin
- **Contraseña**: admin123
- **Base de datos**: MillionRealEstate

### Mongo Express (Interfaz web de MongoDB)
- **URL**: http://localhost:8081

## 📖 Documentación de la API

Una vez que la API esté ejecutándose, puedes acceder a la documentación interactiva de Swagger en:

**http://localhost:5233/swagger**

Desde Swagger podrás:
- Ver todos los endpoints disponibles
- Probar las llamadas a la API
- Ver los esquemas de datos
- Obtener ejemplos de request/response

## 🔐 Autenticación

La API utiliza JWT (JSON Web Tokens) para autenticación. Los endpoints protegidos requieren el header:

```
Authorization: Bearer <tu-jwt-token>
```

## 🏠 Funcionalidades principales

### Propiedades
- **GET /api/Properties**: Listar propiedades con paginación y filtros
- **GET /api/Properties/{id}**: Obtener propiedad por ID
- **GET /api/Properties/owner/{ownerId}**: Obtener propiedades de un propietario
- **POST /api/Properties**: Crear nueva propiedad
- **PUT /api/Properties/{id}**: Actualizar propiedad
- **DELETE /api/Properties/{id}**: Eliminar propiedad

### Propietarios (Owners)
- **GET /api/Owners**: Listar propietarios
- **GET /api/Owners/{id}**: Obtener propietario por ID
- **POST /api/Owners**: Crear nuevo propietario
- **PUT /api/Owners/{id}**: Actualizar propietario

### Imágenes de Propiedades
- **POST /api/PropertyImages**: Subir imagen
- **GET /api/PropertyImages/property/{propertyId}**: Obtener imágenes de una propiedad
- **DELETE /api/PropertyImages/{id}**: Eliminar imagen

### Trazas de Propiedades
- **GET /api/PropertyTraces/property/{propertyId}**: Obtener historial de una propiedad
- **POST /api/PropertyTraces**: Crear nueva traza

## 🗃️ Estructura de datos

### Property (Propiedad)
```json
{
  "id": "guid",
  "name": "string",
  "description": "string",
  "address": "string",
  "price": "decimal",
  "codeInternal": "string",
  "year": "int",
  "ownerId": "guid",
  "images": [],
  "traces": []
}
```

### Owner (Propietario)
```json
{
  "id": "guid",
  "name": "string",
  "address": "string",
  "photo": "string",
  "birthday": "datetime"
}
```

## 🌱 Datos de prueba

La aplicación incluye un seeder que carga datos de prueba automáticamente al iniciar. Esto incluye:
- 3 propietarios de ejemplo
- 6 propiedades con imágenes
- Historial de trazas para algunas propiedades

## 🔍 Ejemplos de uso

### Crear una nueva propiedad

```bash
curl -X POST "http://localhost:5233/api/Properties" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <tu-jwt-token>" \
  -d '{
    "name": "Casa Moderna",
    "description": "Hermosa casa con acabados de lujo",
    "address": "Calle 123 #45-67",
    "price": 500000000,
    "year": 2023,
    "images": []
  }'
```

### Buscar propiedades con filtros

```bash
curl "http://localhost:5233/api/Properties?pageNumber=1&pageSize=10&minPrice=100000000&maxPrice=1000000000"
```

## 🛠️ Desarrollo

### Ejecutar en modo desarrollo

```bash
cd src/Million.Api
dotnet watch run
```

### Ejecutar tests

```bash
dotnet test
```

### Compilar solución completa

```bash
dotnet build
```

## 📁 Estructura del proyecto

```
Million.RealEstate/
├── docker/
│   └── docker-compose.yml          # Configuración de MongoDB
├── src/
│   ├── Million.Api/                # Capa de presentación
│   ├── Million.Application/         # Lógica de aplicación
│   ├── Million.Domain/             # Entidades de dominio
│   ├── Million.Infrastructure/     # Persistencia y servicios
│   └── Million.Tests/              # Pruebas unitarias
├── Million.RealEstate.sln
└── README.md
```

## 🌐 URLs importantes

| Servicio | URL | Descripción |
|----------|-----|-------------|
| API | http://localhost:5233 | API REST principal |
| Swagger | http://localhost:5233/swagger | Documentación interactiva |
| MongoDB | localhost:27017 | Base de datos |
| Mongo Express | http://localhost:8081 | Interfaz web de MongoDB |