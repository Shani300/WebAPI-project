using System.Net;
using System.Net.Http.Json;

namespace WebApi.Tests.Integration;

public class PasswordApiTests : IntegrationTestBase
{
    // The body is a plain JSON string, the way the front end sends it.
    [Theory]
    [InlineData("password", 0)]
    [InlineData("Tr0ub4dor&3-Correct-Horse!", 4)]
    public async Task Post_ReturnsScore(string password, int expectedScore)
    {
        var response = await Client.PostAsJsonAsync("/api/password", password);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedScore, await response.Content.ReadFromJsonAsync<int>());
    }

    [Theory]
    [InlineData("null")]
    [InlineData("")]
    [InlineData("""{"password":"x"}""")]
    public async Task Post_BodyIsNotAString_Returns400(string json)
    {
        var response = await Client.PostAsync("/api/password", Json(json));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
