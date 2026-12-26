using Microsoft.Extensions.Configuration;
using Repository;

namespace WebApi.Tests.Repositories;

// RatingDL.AddRating sends raw SQL to SQL Server, so it needs a real database (an integration test).
// Only the constructor can be checked here.
public class RatingDLTests
{
    [Fact]
    public void Constructor_MissingConnectionString_Throws()
    {
        var configuration = new ConfigurationBuilder().Build();

        Assert.Throws<InvalidOperationException>(() => new RatingDL(configuration));
    }

    [Fact]
    public void Constructor_WithConnectionString_DoesNotThrow()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=(localdb)\\MSSQLLocalDB;Database=Test",
            })
            .Build();

        var exception = Record.Exception(() => new RatingDL(configuration));

        Assert.Null(exception);
    }
}
