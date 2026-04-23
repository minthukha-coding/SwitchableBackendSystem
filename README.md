# SwitchableBackendStarter

A simple .NET starter template showing how to keep your business logic independent from:
- database provider (`SQL Server` or `MySQL`)
- validation implementation (`Local` or `External API`)
- mapper implementation (`AutoMapper` via adapter, or manual mapper)

## Architecture

```text
src/
 ├── SwitchableBackend.Api
 ├── SwitchableBackend.Application
 ├── SwitchableBackend.Domain
 └── SwitchableBackend.Infrastructure
```

## Main idea

- `Application` depends on interfaces only.
- `Infrastructure` provides the real implementations.
- `Api` selects which implementation to use from configuration.

## Configuration example

`appsettings.json`

```json
{
  "DatabaseSettings": {
    "Provider": "SqlServer",
    "ConnectionString": "Server=.;Database=SwitchableBackendDb;User Id=sa;Password=YourPassword123;TrustServerCertificate=True;"
  },
  "ValidationSettings": {
    "Mode": "Local",
    "BaseUrl": "https://validation.example.com/"
  },
  "MappingSettings": {
    "Mode": "AutoMapper"
  }
}
```

## Notes

This project is written as a clean starter template. It may need package restore and environment-specific adjustment before running.

Suggested NuGet packages:
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Pomelo.EntityFrameworkCore.MySql
- AutoMapper
- AutoMapper.Extensions.Microsoft.DependencyInjection
- Swashbuckle.AspNetCore

## Why this structure helps

Your `OrderService` does not care whether:
- the DB is MSSQL or MySQL
- validation is local or external
- mapping is AutoMapper or manual

That means future changes are much easier.
