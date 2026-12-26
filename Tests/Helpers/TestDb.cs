using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Creates EF Core in-memory databases for repository tests.
/// Each call returns options for a new, empty database, so tests never share data.
/// Seed, act and assert with separate MyShopContext instances built from the same options,
/// the way the real app gets a new context per request.
/// Limits: the in-memory provider does not enforce foreign keys or column lengths,
/// and compares strings case-sensitively, unlike SQL Server.
/// </summary>
public static class TestDb
{
    public static DbContextOptions<MyShopContext> CreateOptions() =>
        new DbContextOptionsBuilder<MyShopContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
}
