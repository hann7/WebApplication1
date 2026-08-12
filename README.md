# C# Practice API

A simple REST API built with ASP.NET Core for learning and practicing C# fundamentals.

## Features

- ✅ RESTful API with minimal APIs
- ✅ SQLite database with Entity Framework Core
- ✅ CRUD operations for items
- ✅ OpenAPI/Swagger documentation
- ✅ Async/await patterns

## Tech Stack

- **.NET 10.0**
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM
- **SQLite** - Database
- **OpenAPI** - API documentation

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/) (optional)

## Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/yourusername/WebApplication1.git
   cd WebApplication1
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

The API will start at `https://localhost:5088`

## API Endpoints

All endpoints follow REST conventions and use the `/items` resource.

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/items` | Get all items |
| GET | `/items/{id}` | Get item by ID |
| POST | `/items` | Create a new item |
| PUT | `/items/{id}` | Update an item |
| DELETE | `/items/{id}` | Delete an item |

### Example Requests

**Get all items:**
```bash
curl https://localhost:5088/items
```

**Get item by ID:**
```bash
curl https://localhost:5088/items/1
```

**Create an item:**
```bash
curl -X POST https://localhost:5088/items \
  -H "Content-Type: application/json" \
  -d '{"itemName":"New Item"}'
```

**Update an item:**
```bash
curl -X PUT https://localhost:5088/items/1 \
  -H "Content-Type: application/json" \
  -d '{"itemName":"Updated Item"}'
```

**Delete an item:**
```bash
curl -X DELETE https://localhost:5088/items/1
```

## API Documentation

When running in development, view the OpenAPI/Swagger UI at:
```
https://localhost:5088/openapi/v1.json
```

## Database

The application uses SQLite with a local `app.db` file. Migrations are managed with Entity Framework Core.

**Create a new migration:**
```bash
dotnet ef migrations add MigrationName
```

**Apply migrations:**
```bash
dotnet ef database update
```

## Project Structure

```
├── Program.cs          # Main app configuration and endpoints
├── Data/
│   └── AppDbContext.cs # Entity Framework DbContext
├── Models/
│   └── Item.cs         # Item model
├── Migrations/         # EF Core migrations
├── app.db              # SQLite database
└── README.md           # This file
```

## Learning Goals

This project is a practice ground for:
- ASP.NET Core minimal APIs
- Entity Framework Core ORM
- RESTful API design
- Async/await patterns
- CRUD operations
- Database migrations

## Future Enhancements

- [ ] Input validation with data annotations
- [ ] Pagination and filtering
- [ ] Error handling middleware
- [ ] Unit tests
- [ ] DTOs and mapping
- [ ] React frontend

## License

MIT