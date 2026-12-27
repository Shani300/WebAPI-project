using Microsoft.Extensions.Configuration;
using Repository;

namespace WebApi.Tests.Repositories;

// AddRating needs a real SQL Server, so it is tested in RatingDLDatabaseTests.
// The constructor needs no database, so these tests run on every computer.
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
