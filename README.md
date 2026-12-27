# MyShop Web API

**An online shop with a REST API and a client side, built with ASP.NET Core, Entity Framework Core and SQL Server.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core 10](https://img.shields.io/badge/EF_Core-10-6C3FC5)
![SQL Server](https://img.shields.io/badge/SQL_Server-database--first-A91D22)
![AutoMapper](https://img.shields.io/badge/AutoMapper-16-BE161D)
![NLog](https://img.shields.io/badge/NLog-6-2B6CB0)
![OpenAPI](https://img.shields.io/badge/OpenAPI-Swagger_UI-4C8C2B?logo=openapiinitiative&logoColor=white)
![Tests](https://img.shields.io/badge/tests-xUnit_%2B_Moq-1565C0)

[Getting started](#getting-started) ·
[Architecture](#architecture) ·
[DTOs](#dtos) ·
[REST API](#rest-api) ·
[Database](#database-database-first) ·
[Logging and HTTPS](#logging-and-https) ·
[Configuration](#configuration) ·
[Tests](#tests) ·
[Design principles](#design-principles)


> [!WARNING]
> The project does not include security components at this stage. Use it for development only, and do not sign up with a real password.

## Getting started

### Requirements

- The [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- SQL Server. The default is [LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb), with a database named `MyShop`. To use another server, see [Configuration](#configuration).
- The shop's tables in that database. The repository has no script that creates them.

### Run the app

In a terminal, in the project's main folder, run:

```bash
dotnet dev-certs https --trust    # only the first time, to trust the HTTPS certificate
dotnet run --project WebApi --launch-profile https
```

While the app is running, open the [login page](https://localhost:7027/Home.html) or [Swagger UI](https://localhost:7027/swagger), where you can try all the endpoints.

## Architecture

The solution is split into layers. Each layer is its own project and references only the layers below it:

```text
WebApi (application)  →  Services  →  Repository  →  Entity
   └─ also uses DTOs
```

| Layer | Folder | Responsibility |
|---|---|---|
| **Application** | [`WebApi/`](WebApi) | Controllers, middleware, AutoMapper profile and DI setup. Static files (HTML, CSS, JavaScript) are in [`WebApi/wwwroot`](WebApi/wwwroot). |
| **Services** | [`Services/`](Services) | Business rules, such as order totals and the password policy. |
| **Repository** | [`Repository/`](Repository) | Database access through Entity Framework Core (`MyShopContext`). |
| **Entities** | [`Entity/`](Entity) | The classes that match the database tables. |
| **DTOs** | [`DTOs/`](DTOs) | The objects that the API receives and returns. |

The layers communicate through **dependency injection**: each class asks for interfaces in its constructor, and [Program.cs](WebApi/Program.cs) decides which class stands behind each one. An implementation can be replaced, or mocked in a test, without changing the classes that use it.

### DTOs

A DTO (Data Transfer Object) carries data between the client and the server. Entities describe how data is stored, and DTOs describe what the API accepts and returns. Keeping them apart means that:

- **Private data stays private.** `UserDTOResponse` has no password field.
- **Clients set only what they are allowed to.** `OrderDTORequest` has no total and no date, because the server sets them.
- **The database can change without changing the API.** A new column is not exposed until it is added to a DTO.

```csharp
public record OrderItemDTORequest(int ProductId, int Quantity);
```

The DTOs are C# `record` types, which suit data transfer: one line defines the whole type, its values do not change after it is created, and two records with the same values are equal. **AutoMapper** converts between DTOs and entities, with all the mappings in [AutoMapper.cs](WebApi/AutoMapper.cs).

## REST API

The API follows REST principles: resources have addresses (`/api/products`, `/api/orders/5`), HTTP methods say what to do, status codes say what happened, and the server keeps no session.

All the endpoints are listed in **Swagger UI**, at `/swagger`. It is based on the project's OpenAPI document and is available only in the development environments (`Development`, `Home` and `School`).

## Database (database-first)

The data is stored in SQL Server and accessed through **Entity Framework Core**, the project's ORM.

The project follows the **database-first** approach: the database is created first, and the C# code is generated from it. To change the model:

1. Change the tables in SQL Server.
2. Use [EF Core Power Tools](https://github.com/ErikEJ/EFCorePowerTools) to generate the entities and `MyShopContext` again. Do not edit them by hand.

EF Core migrations are not used at this stage.

## Logging and HTTPS

- **Errors:** [ErrorHandlingMiddleware](WebApi/ErrorHandlingMiddleware.cs) catches unhandled exceptions, logs them with **NLog** and returns an empty `500` response.
- **Requests:** [RatingMiddleware](WebApi/RatingMiddleware.cs) records every API request in the `RATING` table.
- **HTTPS:** `UseHttpsRedirection()` redirects HTTP requests to HTTPS.

## Configuration

The project is developed on more than one computer, and each has its own database. So the shared settings are in `appsettings.json`, and each environment has a small file with only what is different, such as `appsettings.Home.json` and `appsettings.School.json`. The `ASPNETCORE_ENVIRONMENT` variable selects the file, and the code stays the same everywhere.

**What you may need to change:**

- **The database:** put your own server and database names in `DefaultConnection`, in [appsettings.Home.json](WebApi/appsettings.Home.json), the default environment:

  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;Integrated Security=True;Trust Server Certificate=True"
    }
  }
  ```

- **The environment:** change `ASPNETCORE_ENVIRONMENT` in [launchSettings.json](WebApi/Properties/launchSettings.json), in the profile that you run.
- **The password policy:** change `PasswordPolicy:MinimumScore` in [appsettings.json](WebApi/appsettings.json), from 0 (any password) to 4 (very strong). In the `Development` environment, change it in [appsettings.Development.json](WebApi/appsettings.Development.json).

## Tests

```bash
dotnet test WebApi.slnx
dotnet test WebApi.slnx --filter "FullyQualifiedName~OrdersServicesTests"    # a specific test, by class or method name
```

More than 270 unit and integration tests cover every layer, the middleware and the mappings, including edge cases. They never touch the shop database. A few need LocalDB, and are skipped if it is not installed.

## Design principles

- **One job per layer:** controllers handle HTTP, services hold the business rules, repositories access the data.
- **Interfaces, not implementations:** classes depend on what a service does, not on how it does it.
- **The server decides:** dates and order totals never come from the client.
- **Built to scale:** database calls are asynchronous, no session is kept in memory, and the database does the paging.
- **Clean code:** standard C# naming, short methods and comments that explain why. The rules are in [clean-code.md](.claude/rules/clean-code.md).
