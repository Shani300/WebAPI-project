using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Integration;

/// <summary>
/// xUnit creates the class again for every test, so each test gets its own application and an empty database.
/// </summary>
public abstract class IntegrationTestBase : IDisposable
{
    // https, so UseHttpsRedirection lets the requests through.
    protected static readonly WebApplicationFactoryClientOptions ClientOptions = new()
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
    };

    protected ShopApiFactory Factory { get; } = new();

    protected HttpClient Client { get; }

    protected IntegrationTestBase()
    {
        Client = Factory.CreateClient(ClientOptions);
    }

    public void Dispose()
    {
        Factory.Dispose();
        GC.SuppressFinalize(this);
    }

    protected void Seed(params object[] entities)
    {
        using var db = Factory.CreateDbContext();
        db.AddRange(entities);
        db.SaveChanges();
    }

    // Raw JSON lets a test send what a typed DTO cannot, such as a missing field or a wrong type.
    protected static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

    protected static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        T? body = await response.Content.ReadFromJsonAsync<T>();
        Assert.NotNull(body);
        return body;
    }

    // Checks the field name too, so a 400 for a different reason does not pass.
    protected static async Task AssertValidationErrorAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await ReadAsync<ValidationProblemDetails>(response);
        Assert.Contains(field, problem.Errors.Keys);
    }
}
