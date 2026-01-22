# C# REST API Assignment

## Overview
This project is a **Simple REST API** built with **ASP.NET Core .NET 8** to demonstrate backend fundamentals, clean architecture, and best practices. The API provides basic CRUD operations and is designed to run on a **Unix-based environment (WSL Ubuntu)** as required by the assignment.

The focus of this project is:
- Clean layered architecture
- Dependency Injection
- Async programming
- Clear API documentation
- Easy local execution on Linux / WSL

---

## Tech Stack
- **.NET 8.0**
- **ASP.NET Core Web API**
- **C#**
- **Swagger / OpenAPI**
- **In-memory data store**
- **ILogger structured logging**

---

## Architecture
This project follows a **Controller – Service – Repository** pattern.

```
Controller  ->  Service  ->  Repository  ->  In-memory Store
```

### Responsibilities
- **Controller**: Handle HTTP requests & responses
- **Service**: Business logic & validation
- **Repository**: Data access abstraction
- **Models**: Entities and DTOs

---

## Project Structure
```
RestApi/
├── Controllers/
│   ├── ItemsController.cs
│   └── HealthController.cs
├── Services/
│   ├── IItemService.cs
│   └── ItemService.cs
├── Repositories/
│   ├── IItemRepository.cs
│   └── ItemRepository.cs
├── Models/
│   ├── Item.cs
│   ├── CreateItemDto.cs
│   └── UpdateItemDto.cs
├── Program.cs
├── appsettings.json
└── RestApi.csproj
```

---

## Prerequisites
- **WSL Ubuntu** (Windows users)
- **.NET 8.0 SDK** or later

---

## Running on WSL Ubuntu

### 1. Install .NET 8 on WSL
```bash
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0

# Add to PATH
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$PATH:$DOTNET_ROOT:$DOTNET_ROOT/tools

dotnet --version
```

---

### 2. Navigate to Project Folder
```bash
cd "your directory file"
```

---

### 3. Restore & Run
```bash
dotnet restore
dotnet run
```

The API will start on:
```
http://localhost:5000
```

---

## API Endpoints

### Health Check
```
GET /api/health
```
Response:
```json
{
  "status": "healthy",
  "service": "REST API",
  "timestamp": "2026-01-22T10:00:00Z",
  "version": "1.0.0"
}
```

---

### Get All Items
```
GET /api/items
```

---

### Get Item by ID
```
GET /api/items/{id}
```

---

### Create Item
```
POST /api/items
```
Body:
```json
{
  "name": "Laptop",
  "description": "High performance laptop"
}
```

---

### Update Item
```
PUT /api/items/{id}
```

---

### Delete Item
```
DELETE /api/items/{id}
```

---

## Swagger Documentation
Swagger UI is available at:
```
http://localhost:5000/swagger
```

This provides:
- Interactive API testing
- Request/response models
- Endpoint documentation

---

## Best Practices Implemented
- Layered architecture
- SOLID principles
- Dependency Injection
- Async/Await
- Structured logging
- Input validation
- Clear error handling

---

## Notes
- Uses **in-memory storage** for simplicity
- No external database required
- Designed for easy demo and review

---

## Author
**Muhamad Agung Gumelar**  
Full Stack Developer – Technical Assignment

