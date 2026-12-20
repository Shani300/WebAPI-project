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
- **Services**: one `I*Services`/`*Services` pair per aggregate, with business rules on top of the repositories. A service may use several repositories (`OrdersServices` also uses the Products and Users repositories). Passwords need a strength score > 2 (`IPasswordValidity`); signup checks this in `UsersServices`, user update checks it in `UsersController`.
- **DTOs**: C# positional `record`s with validation attributes, usually split into `*DTORequest` / `*DTOResponse`. Requests hold only what the client may set. Responses never include the password.
- **WebApi**: controllers under `api/[controller]`. Controllers map DTO ↔ Entity with `IMapper`, so services and repositories work only with entities.

Key conventions that span files:
- New aggregates need the interface/implementation registered in `WebApi/Program.cs` (everything is `AddTransient`, including the `DbContext`).
- Mappings live in a single profile, `WebApi/AutoMapper.cs` (`AutoMapping`). DTO records are positional, so flattened fields (e.g. `CategoryName`, `ProductName`) are mapped with `ForCtorParam`. The repository must `.Include(...)` the navigation property, or the value will be null.
- Services and repositories signal "not found / invalid" by returning `null` (`RemoveUser` returns `-1`), and controllers turn that into `NotFound()`/`BadRequest()`. Successful update/delete returns `NoContent()`, create returns `CreatedAtAction(...)`.
- Database access is async through all layers.
- The server sets an order's `Date` and `OrderSum`: `OrdersServices.AddOrder` calculates the sum from product prices in the DB, and returns `null` for an unknown user or product.
- Inject `ILogger<T>`, not the non-generic `ILogger`, which DI cannot resolve.

## Other pieces

- `WebApi/wwwroot/`: a static HTML/JS front end served by `UseStaticFiles` that calls the API.
- Logging: NLog (`WebApi/nlog.config`) writes JSON logs to `c:\tmp\` and has a Mail target.
- MCP: `.mcp.json` starts a read-only Data API builder server (`myshop-db`) for the database. Tables and permissions are in `.claude/mcps/shop-db.json`; update it when the DB schema changes. Setup: run `dotnet tool restore` and create a `.env` in the repo root with `MY_SHOP_DB_CONNECTION_STRING`.
