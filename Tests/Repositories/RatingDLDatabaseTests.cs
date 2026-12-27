using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Repository;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Repositories;

// AddRating sends raw SQL, so these tests run it against a real SQL Server (LocalDB).
public class RatingDLDatabaseTests : IClassFixture<RatingDatabase>, IAsyncLifetime
{
    private readonly RatingDatabase _database;

    public RatingDLDatabaseTests(RatingDatabase database)
    {
        _database = database;
    }

    // The tests share one database, so each one starts with an empty table.
    public Task InitializeAsync() => _database.ClearAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [LocalDbFact]
    public async Task AddRating_SavesEveryValueInItsOwnColumn()
    {
        var saved = await AddAndReadBackAsync(new Rating
        {
            Host = "localhost:5058",
            Method = "POST",
            Path = "/api/users/login",
            Referer = "http://localhost:5058/Home.html",
            UserAgent = "TestBrowser/1.0",
            RecordDate = new DateTime(2026, 12, 27, 10, 30, 15),
        });

        Assert.Equal("localhost:5058", saved.Host);
        // METHOD is nchar(10), so SQL Server pads it with spaces.
        Assert.Equal("POST", saved.Method.TrimEnd());
        Assert.Equal("/api/users/login", saved.Path);
        Assert.Equal("http://localhost:5058/Home.html", saved.Referer);
        Assert.Equal("TestBrowser/1.0", saved.UserAgent);
        Assert.Equal(new DateTime(2026, 12, 27, 10, 30, 15), saved.RecordDate);
    }

    [LocalDbFact]
    public async Task AddRating_NullValues_AreSavedAsNull()
    {
        var saved = await AddAndReadBackAsync(new Rating());

        Assert.Null(saved.Host);
        Assert.Null(saved.Method);
        Assert.Null(saved.Path);
        Assert.Null(saved.Referer);
        Assert.Null(saved.UserAgent);
        Assert.Null(saved.RecordDate);
    }

    [LocalDbFact]
    public async Task AddRating_ValuesLongerThanTheColumns_AreCutToTheColumnSize()
    {
        var saved = await AddAndReadBackAsync(new Rating
        {
            Host = new string('h', 51),
            Method = new string('m', 11),
            Path = new string('p', 51),
            Referer = new string('r', 101),
        });

        Assert.Equal(new string('h', 50), saved.Host);
        Assert.Equal(new string('m', 10), saved.Method);
        Assert.Equal(new string('p', 50), saved.Path);
        Assert.Equal(new string('r', 100), saved.Referer);
    }

    // USER_AGENT is nvarchar(max). 4000 is the longest nvarchar with a fixed size, so the test goes past it.
    [LocalDbFact]
    public async Task AddRating_VeryLongUserAgent_IsSavedInFull()
    {
        string userAgent = new string('u', 5000);

        var saved = await AddAndReadBackAsync(new Rating { UserAgent = userAgent });

        Assert.Equal(userAgent, saved.UserAgent);
    }

    [LocalDbFact]
    public async Task AddRating_HebrewText_IsSavedCorrectly()
    {
        var saved = await AddAndReadBackAsync(new Rating { Path = "/api/מוצרים" });

        Assert.Equal("/api/מוצרים", saved.Path);
    }

    [LocalDbFact]
    public async Task AddRating_SqlInValue_IsSavedAsPlainText()
    {
        const string sql = "'); DROP TABLE RATING;--";

        var saved = await AddAndReadBackAsync(new Rating { UserAgent = sql });

        Assert.Equal(sql, saved.UserAgent);
    }

    // RatingMiddleware logs the failure, so RatingDL must not hide it.
    // Without ConnectRetryCount=0, SqlClient waits 10 seconds and tries again.
    [LocalDbFact]
    public async Task AddRating_DatabaseDoesNotExist_Throws()
    {
        var ratingDL = CreateRatingDL(_database.ConnectionString + "_missing;ConnectRetryCount=0");

        await Assert.ThrowsAsync<SqlException>(() => ratingDL.AddRating(new Rating()));
    }

    private async Task<Rating> AddAndReadBackAsync(Rating rating)
    {
        await CreateRatingDL(_database.ConnectionString).AddRating(rating);

        return Assert.Single(await _database.GetRatingsAsync());
    }

    private static RatingDL CreateRatingDL(string connectionString) =>
        new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
            })
            .Build());
}
