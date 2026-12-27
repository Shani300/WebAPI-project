using System.Data;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Repository
{
    public class RatingDL : IRatingDL
    {
        private const string ConnectionStringName = "DefaultConnection";

        // Column sizes of the RATING table. Longer values are cut to the size instead of failing the insert.
        private const int HostMaxLength = 50;
        private const int MethodLength = 10;
        private const int PathMaxLength = 50;
        private const int RefererMaxLength = 100;
        private const int UnlimitedLength = -1;

        private const string InsertRatingQuery =
            "INSERT INTO RATING (HOST, METHOD, PATH, REFERER, USER_AGENT, Record_Date) " +
            "VALUES (@Host, @Method, @Path, @Referer, @UserAgent, @RecordDate)";

        private readonly string _connectionString;

        public RatingDL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is missing.");
        }

        public async Task AddRating(Rating rating)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(InsertRatingQuery, connection);

            command.Parameters.Add("@Host", SqlDbType.NVarChar, HostMaxLength).Value = ToDbValue(rating.Host);
            command.Parameters.Add("@Method", SqlDbType.NChar, MethodLength).Value = ToDbValue(rating.Method);
            command.Parameters.Add("@Path", SqlDbType.NVarChar, PathMaxLength).Value = ToDbValue(rating.Path);
            command.Parameters.Add("@Referer", SqlDbType.NVarChar, RefererMaxLength).Value = ToDbValue(rating.Referer);
            command.Parameters.Add("@UserAgent", SqlDbType.NVarChar, UnlimitedLength).Value = ToDbValue(rating.UserAgent);
            command.Parameters.Add("@RecordDate", SqlDbType.DateTime).Value = ToDbValue(rating.RecordDate);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        // ADO.NET needs DBNull.Value, not null, to store NULL.
        private static object ToDbValue(object? value) => value ?? DBNull.Value;
    }
}
