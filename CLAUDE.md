# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

- Build the solution: `dotnet build WebApi.slnx`
- Run the API: `dotnet run --project WebApi` (http://localhost:5058, or `--launch-profile https` for https://localhost:7027)
- Swagger UI: `/swagger` in the Development, Home and School environments (it reads `/openapi/v1.json`). `WebApi/WebApi.http` has one sample request, which gets the front end's `Home.html`; it has no API requests.
- Run all tests: `dotnet test WebApi.slnx`. Run one class or test: `dotnet test WebApi.slnx --filter "FullyQualifiedName~OrdersServicesTests"`.
- No linter is configured.

The database is SQL Server. The connection string has the same key, `DefaultConnection`, in three settings files, and the environment picks the value: `appsettings.Home.json` (LocalDB, database `MyShop`) or `appsettings.School.json` (`SRV2\PUPILS`, database `Shanis_shop`). `appsettings.json` holds the LocalDB string as the default for any other environment. To switch databases, change `ASPNETCORE_ENVIRONMENT` (`Home` or `School`) in all three profiles of `WebApi/Properties/launchSettings.json` (now `Home`), not the code. The key name is used in `Program.cs` and in `ConnectionStringName` in `Repository/RatingDL.cs`; to rename it, change both, the three settings files, `RatingDLTests` and `RatingDLDatabaseTests`.

There are no EF migrations. `Repository/MyShopContext.cs` was generated database-first by EF Core Power Tools (`Repository/efpt.config.json`, fluent API only), so schema changes are made in the DB and then the context is regenerated. The entities are generated into the Entity project (`OutputPath: ..\Entity`, namespace `Entities`). Don't hand-edit generated files; validation attributes belong on the DTOs. The `RATING` table is not in the context (see Rating below).

## Architecture

An online-shop Web API (.NET 10, solution file `WebApi.slnx`), layered as separate projects:

WebApi (controllers, AutoMapper, DI) → Services → Repository (EF DbContext) → Entity
DTOs is referenced only by WebApi and Tests. Tests references all five projects.

- **Entity** (`Entity/Entities.csproj`): generated entities (User, Product, Category, Order, OrderItem) and handwritten classes (LoginUser, Rating, and Password, which is unused). It has no dependencies.
- **Repository**: `MyShopContext` plus one `I*Repository`/`*Repository` pair per aggregate (Users, Products, Orders, Categories).
- **Services**: one `I*Services`/`*Services` pair per aggregate, with business rules on top of the repositories. A service may use several repositories (`OrdersServices` also uses the Products and Users repositories; its file is `Services/OrderServices.cs`). Passwords need a zxcvbn strength score (0 to 4) of at least `PasswordPolicy:MinimumScore`, which is set in both `appsettings.json` and `appsettings.Development.json`; a missing value throws. `UsersServices` checks this for both signup and user update and returns `null` for a weak password; `POST api/password` only returns the score to the front end. `UsersController.Put` calls `GetUserByID` first, so an unknown user gets 404 and a weak password gets 400.
- **DTOs**: C# positional `record`s with validation attributes, usually split into `*DTORequest` / `*DTOResponse`. Requests hold only what the client may set. Responses never include the password.
- **WebApi**: controllers under `api/[controller]`, middleware, AutoMapper and DI. Controllers map DTO ↔ Entity with `IMapper`, so services and repositories work only with entities.
- **Tests** (`Tests/WebApi.Tests.csproj`): xUnit + Moq, organised by layer (Controllers, Services, Repositories, Mapping, Middleware), plus `Integration` for HTTP tests of the whole application.

### Request pipeline and Rating

`Program.cs` order matters:
1. `ErrorHandlingMiddleware` is first. It logs any unhandled exception and returns an empty 500, or rethrows if the response has already started.
2. `UseHttpsRedirection`, then `UseStaticFiles` for `wwwroot`.
3. `MapWhen` sends only `/api` requests to a separate branch with its own `UseRouting`/`UseAuthorization`/`UseEndpoints`. The branch does not return to the main pipeline, so anything API-related (including new middleware) goes inside it.
4. `RatingMiddleware` runs in that branch and writes every API request (host, method, path, referer, user agent, date) to the `RATING` table. It is a request log, not product ratings. A failed insert is only logged, so it never fails the request.

Rating does not follow the usual naming or data access: it uses `IRatingBL`/`RatingBL` (Services) and `IRatingDL`/`RatingDL` (Repository), and `RatingDL` inserts with raw ADO.NET (`SqlConnection`) instead of EF. `RATING` is left out of `efpt.config.json`, so regenerating the context does not add it. `RatingDL` truncates values to the column sizes, so keep its length constants in step with the table.

Middleware is created once per app, so scoped/transient dependencies (`IRatingBL`, `ILogger<T>`) are parameters of `Invoke`, not of the constructor.

Key conventions that span files:
- New aggregates need the interface/implementation registered in `WebApi/Program.cs` (everything is `AddTransient`, including the `DbContext`).
- Mappings live in a single profile, `WebApi/AutoMapper.cs` (`AutoMapping`). DTO records are positional, so flattened fields (e.g. `CategoryName`, `ProductName`) are mapped with `ForCtorParam`. The repository must `.Include(...)` the navigation property, or the value will be null.
- Services and repositories signal "not found / invalid" by returning `null`, and controllers turn that into `NotFound()`/`BadRequest()`. Successful update returns `NoContent()`, create returns `CreatedAtAction(...)`.
- Users cannot be deleted: there is no delete endpoint, service or repository method, because a user's orders reference them.
- Database access is async through all layers.
- The server sets an order's `Date` and `OrderSum`: `OrdersServices.AddOrder` calculates the sum from product prices in the DB, and returns `null` for an unknown user or product, an order with no items, or a quantity of 0 or less.
- Product paging (`GET api/products`): `position` is the 1-based page number and `skip` is the page size (defaults 1 and 10); a value below 1 returns 400. Results are sorted by price, then id. The response is `ProductsPageDTOResponse`: `Products` (the requested page) and `TotalCount` (all products that match the filters). The service and repository return them as a tuple.
- Login (`POST api/users/login`) returns 404 for a wrong email or password, and `home.js` depends on it.
- There is no authentication: `UseAuthorization` is in the pipeline, but every endpoint is open. Passwords are stored and compared as plain text.
- Inject `ILogger<T>`, not the non-generic `ILogger`, which DI cannot resolve.

## Tests

Helpers in `Tests/Helpers/`:
- `TestDb.CreateOptions()` gives a new, empty EF Core in-memory database for each call. Repository tests seed, act and assert with separate `MyShopContext` instances built from the same options. The in-memory provider does not enforce foreign keys or column lengths and compares strings case-sensitively, unlike SQL Server.
- `TestMapper.Create()` builds the real `AutoMapping` profile, so controller tests also cover the mappings. Controller tests mock the `I*Services` interface; service tests mock the `I*Repository` interfaces.
- `VerifyLogged(...)` on a `Mock<ILogger<T>>` checks logging, since `LogError`/`LogInformation` are extension methods Moq cannot verify directly.
- `TestConfiguration.WithMinimumScore(...)` builds an in-memory `IConfiguration` with the password policy, so tests do not read the appsettings files.
- `ShopApiFactory` (a `WebApplicationFactory<Program>`) runs the real `Program.cs` in memory, in the `Testing` environment. It replaces only the database (in-memory), `IRatingDL` (`RecordingRatingDL`, which keeps the ratings in a list) and the logging providers (NLog writes to `c:\tmp\` and can send mail). Classes in `Tests/Integration/` inherit `IntegrationTestBase`, so each test gets its own application and an empty database. DTO validation attributes, routing, middleware order and DI are tested only there, because calling a controller directly skips them.

Things to keep in sync:
- `Mapping/AutoMappingTests.Configuration_OnlyRequestMapsHaveUnmappedMembers` pins the members that `OrderDTORequest` and `OrderItemDTORequest` leave unmapped on purpose. A mapping change that adds or removes an unmapped member must update that list.
- `RatingDL.AddRating` is tested in `RatingDLDatabaseTests` against a real SQL Server: `RatingDatabase` creates a temporary LocalDB database and drops it at the end, so `MyShop` is never touched. These tests use `[LocalDbFact]`, which skips them (with a reason) where LocalDB is not installed. `RatingDatabase` has its own copy of the `RATING` table definition, so update it when the table changes.

## Other pieces

- `WebApi/wwwroot/`: a static HTML/JS front end served by `UseStaticFiles` (`Home.html` for login/signup, then `UserDetailes.html`) that calls `api/users` and `api/password`.
- Logging: NLog (`WebApi/nlog.config`) writes JSON logs to `c:\tmp\` and has a Mail target. Claude Code settings deny reading `nlog.config`.
- `.claude/`: shared `settings.json` (allows build/restore and read-only git; asks before `dotnet run`, `dotnet tool install/update/uninstall`, `git commit` and `git push`; denies `git reset --hard`, `git clean`, reading `.env`, changing the database, and changing the MCP setup), coding rules in `.claude/rules/clean-code.md`, and the `write-endpoint` skill for controller actions.
- MCP: `.mcp.json` starts a read-only Data API builder server (`myshop-db`) for the database. Tables and permissions are in `.claude/mcps/shop-db.json`. Only the user edits the MCP setup (`.mcp.json`, `.claude/mcps/`, `dotnet-tools.json`, `.env`): when the DB schema changes, tell the user what to update in `shop-db.json`, and that `Password` must stay excluded from the `User` entity. To read data, use the MCP tools; `sqlcmd` and similar database tools are denied. Setup: run `dotnet tool restore` and create a `.env` in the repo root with `MY_SHOP_DB_CONNECTION_STRING`. `.env` is not in git, so each computer has its own; it must name the same database as the current `ASPNETCORE_ENVIRONMENT`.
