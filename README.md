# JobCarder

A job card management system built with Blazor and PostgreSQL.

## Tech Stack

- **Frontend:** Blazor Server (.NET 8)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core with Npgsql

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/)

### Setup

1. Update the connection string in `src/JobCarder.Web/appsettings.json`
2. Run database migrations:
   ```bash
   cd src/JobCarder.Web
   dotnet ef database update
   ```
3. Run the application:
   ```bash
   dotnet run --project src/JobCarder.Web
   ```

## Project Structure

```
JobCarder/
├── src/
│   └── JobCarder.Web/          # Blazor Server application
│       ├── Components/         # Razor components
│       ├── Data/               # DbContext and data access
│       ├── Models/             # Domain models
│       └── wwwroot/            # Static assets
└── JobCarder.sln
```
