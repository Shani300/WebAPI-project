using Entities;
using Microsoft.Data.SqlClient;

namespace WebApi.Tests.Helpers;

/// <summary>
/// A temporary LocalDB database with only the RATING table. It is created before the first test of the class
/// and dropped after the last one, so the tests never touch the real shop database.
/// </summary>
public class RatingDatabase : IAsyncLifetime
{
    // Without pooling no connection stays open, so the database can be dropped at the end.
    private const string Server =
        @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Trust Server Certificate=True;Pooling=False;";
    private const string MasterConnectionString = Server + "Initial Catalog=master";

    // The same columns as the real table. When it changes, change this too.
    private const string CreateTableQuery = """
        CREATE TABLE RATING (
            RATING_ID int IDENTITY PRIMARY KEY,
            HOST nvarchar(50) NULL,
            METHOD nchar(10) NULL,
            PATH nvarchar(50) NULL,
            REFERER nvarchar(100) NULL,
            USER_AGENT nvarchar(max) NULL,
            Record_Date datetime NULL)
        """;

    private const string SelectRatingsQuery =
        "SELECT HOST, METHOD, PATH, REFERER, USER_AGENT, Record_Date FROM RATING ORDER BY RATING_ID";

    // A random name, so two test runs at the same time do not disturb each other.
    private readonly string _name = $"RatingTests_{Guid.NewGuid():N}";

    public string ConnectionString => $"{Server}Initial Catalog={_name}";

    // xUnit creates the fixture even when every test in the class is skipped, so it checks for LocalDB as well.
    public async Task InitializeAsync()
    {
        if (!LocalDb.IsInstalled)
            return;
        await ExecuteAsync(MasterConnectionString, $"CREATE DATABASE [{_name}]");
        await ExecuteAsync(ConnectionString, CreateTableQuery);
    }

    public async Task DisposeAsync()
    {
        if (!LocalDb.IsInstalled)
            return;
        await ExecuteAsync(MasterConnectionString, $"DROP DATABASE [{_name}]");
    }

    public Task ClearAsync() => ExecuteAsync(ConnectionString, "DELETE FROM RATING");

    public async Task<List<Rating>> GetRatingsAsync()
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        using var command = new SqlCommand(SelectRatingsQuery, connection);
        using var reader = await command.ExecuteReaderAsync();
        var ratings = new List<Rating>();
        while (await reader.ReadAsync())
        {
            ratings.Add(new Rating
            {
                Host = (reader["HOST"] as string)!,
                Method = (reader["METHOD"] as string)!,
                Path = (reader["PATH"] as string)!,
                Referer = (reader["REFERER"] as string)!,
                UserAgent = (reader["USER_AGENT"] as string)!,
                RecordDate = reader["Record_Date"] as DateTime?,
            });
        }
        return ratings;
    }

    private static async Task ExecuteAsync(string connectionString, string query)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        using var command = new SqlCommand(query, connection);
        await command.ExecuteNonQueryAsync();
    }
}
