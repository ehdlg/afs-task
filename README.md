# AFS .NET Developer Test - Leetspeak Translator App

This is a simple, modular ASP.NET Core MVC application built as part of the AFS .NET Developer Test. The app allows users to input text and translate it into "l33tsp34k" using the [Fun Translations API](https://funtranslations.com/api).

All translations are recorded to a database for future analysis. The application includes search and filter capabilities for the translation history.

---

## Features

- **Leetspeak Translation** via external API
- **Persistent Translation History** with:
  - Search by text or translator
  - Filter by date range
- **Stored Procedure** support (SQL Server)
- **Unit Test Support**
- **Docker and Docker Compose support**
- Cleanly structured and maintainable 

---

## Technologies Used

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core (SQLite for local dev, SQL Server for production/Docker)
- Docker / Docker Compose

---

## Getting Started

### Option 1: Run via Docker Compose (SQL Server)

> Requires Docker and Docker Compose

```bash
docker compose up -d
```

- The web app will be available at: [http://localhost:8080](http://localhost:8080)
- A SQL Server container is started as the database provider
- Stored procedures are created on startup

To stop the app:

```bash
docker compose down
```

---

### Option 2: Run Locally with .NET CLI (SQLite by Default)

> Requires [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

1. Restore dependencies:

```bash
dotnet restore
```

2. Build and run the application:

```bash
dotnet run --project afs.csproj
```

- The app will run at: [http://localhost:5134](http://localhost:5134)
- Uses **SQLite** as the default database provider
- No additional setup or services are required

---

## Database Configuration

The application supports both **SQLite** and **SQL Server**.

| Environment | Provider     | Behavior                          |
|-------------|--------------|-----------------------------------|
| Local CLI   | SQLite       | File-based DB (no setup needed)  |
| Docker      | SQL Server   | Uses `sqlserver` service          |

**Stored Procedures** are only supported and created when using SQL Server (i.e., Docker or a real SQL instance). The file is located at:

```
Models/Sql/StoredProcedures.sql
```

---

## Project Structure

```
afs/
├── Controllers/
├── Models/
│   ├── Sql/StoredProcedures.sql
│   ├── External/
├── Services/
├── Views/
├── wwwroot/
├── afs.csproj
└── Program.cs
```

---

## Unit Testing

Unit tests are located in the `afs.Tests` project and use `Moq` for mocking dependencies.

To run tests:

```bash
dotnet test
```

---
