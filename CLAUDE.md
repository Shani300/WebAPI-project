# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

- Build the solution: `dotnet build WebApi.slnx`
- Run the API: `dotnet run --project WebApi` (http://localhost:5058, or `--launch-profile https` for https://localhost:7027)
- Swagger UI: `/swagger` in Development (it reads `/openapi/v1.json`). Sample requests are in `WebApi/WebApi.http`.
- There are no test projects and no linter configured.

The database is SQL Server through EF Core. `Program.cs` uses the `"Home"` connection string (LocalDB, database `MyShop`). `appsettings.json` also has a `"School"` string; to switch, change the name in `GetConnectionString(...)`. There are no EF migrations. `Repository/MyShopContext.cs` was generated database-first by EF Core Power Tools (`Repository/efpt.config.json`, fluent API only), so schema changes are made in the DB and then the context is regenerated.

## Architecture

An online-shop Web API (.NET 10, solution file `WebApi.slnx`), layered as separate projects:

WebApi (controllers, AutoMapper, DI) → Services → Repository (EF DbContext) → Entity
DTOs is referenced only by WebApi.

- **Entity**: EF entity classes (User, Product, Category, Order, OrderItem, LoginUser, Password). It has no dependencies.
- **Repository**: `MyShopContext` plus one `I*Repository`/`*Repository` pair per aggregate (Users, Products, Orders, Categories).
- **Services**: one `I*Services`/`*Services` pair per aggregate, with business rules on top of the repositories. Password strength uses zxcvbn (`PasswordStrength : IPasswordValidity`). Signup and user updates reject a score ≤ 2.
- **DTOs**: C# `record`s with data annotations, usually split into `*DTORequest` / `*DTOResponse`.
- **WebApi**: controllers under `api/[controller]`. Controllers map DTO ↔ Entity with `IMapper`, so services and repositories work only with entities.

Key conventions that span files:
- New aggregates need the interface/implementation registered in `WebApi/Program.cs` (everything is `AddTransient`, including the `DbContext`).
- Mappings live in a single profile, `WebApi/AutoMapper.cs` (`AutoMapping`). DTO records are positional, so flattened fields (e.g. `CategoryName`, `ProductName`) are mapped with `ForCtorParam`. The repository must `.Include(...)` the navigation property, or the value will be null.
- Services and repositories signal "not found / invalid" by returning `null`, and controllers turn that into `NotFound()`/`BadRequest()`.

## Other pieces

- `WebApi/wwwroot/`: a static HTML/JS front end (`Home.html`, `UserDetailes.html`) served by `UseStaticFiles` that calls the API.
- Logging: NLog (`WebApi/nlog.config`) writes JSON logs to `c:\tmp\` and has a Mail target.
- The project is in the middle of moving controllers to DTOs (latest commit: "First transforming into DTO's"), so some endpoints may still be unfinished (e.g. user delete is a stub that returns -1).
