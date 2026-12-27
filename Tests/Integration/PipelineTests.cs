using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Services;

namespace WebApi.Tests.Integration;

// Program.cs: the middleware order, the /api branch and the settings per environment.
public class PipelineTests : IntegrationTestBase
{
    [Fact]
    public async Task ApiRequest_IsRecordedWithItsDetails()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/categories");
        request.Headers.Referrer = new Uri("https://localhost/Home.html");
        request.Headers.UserAgent.ParseAdd("TestBrowser/1.0");

        await Client.SendAsync(request);

        var rating = Assert.Single(Factory.RatingDL.Ratings);
        Assert.Equal("localhost", rating.Host);
        Assert.Equal("GET", rating.Method);
        Assert.Equal("/api/categories", rating.Path);
        Assert.Equal("https://localhost/Home.html", rating.Referer);
        Assert.Equal("TestBrowser/1.0", rating.UserAgent);
    }

    [Theory]
    [InlineData("/api/users/999", HttpStatusCode.NotFound)]
    [InlineData("/api/users/abc", HttpStatusCode.BadRequest)]
    [InlineData("/api/noSuchController", HttpStatusCode.NotFound)]
    public async Task FailedApiRequest_IsRecordedToo(string path, HttpStatusCode expectedStatus)
    {
        var response = await Client.GetAsync(path);

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(path, Assert.Single(Factory.RatingDL.Ratings).Path);
    }

    [Theory]
    [InlineData("/Home.html", HttpStatusCode.OK)]
    [InlineData("/home.js", HttpStatusCode.OK)]
    [InlineData("/noSuchPage.html", HttpStatusCode.NotFound)]
    [InlineData("/apiary", HttpStatusCode.NotFound)]
    public async Task RequestOutsideApi_IsNotRecorded(string path, HttpStatusCode expectedStatus)
    {
        var response = await Client.GetAsync(path);

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Empty(Factory.RatingDL.Ratings);
    }

    [Fact]
    public async Task RecordingFails_RequestStillSucceeds()
    {
        Factory.RatingDL.Failure = new InvalidOperationException("RATING is down");

        var response = await Client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UnhandledException_Returns500WithEmptyBodyAndIsRecorded()
    {
        var categoriesServices = new Mock<ICategoriesServices>();
        categoriesServices.Setup(service => service.GetCategories())
            .ThrowsAsync(new InvalidOperationException("secret details"));
        using var client = CreateClient(builder => builder.ConfigureTestServices(services =>
            services.Replace(ServiceDescriptor.Singleton(categoriesServices.Object))));

        var response = await client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync());
        Assert.Single(Factory.RatingDL.Ratings);
    }

    [Fact]
    public async Task HttpRequest_IsRedirectedToHttpsBeforeItIsRecorded()
    {
        using var client = CreateClient(
            builder => builder.UseSetting("https_port", "443"),
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("http://localhost"),
                AllowAutoRedirect = false,
            });

        var response = await client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.Equal("https://localhost/api/categories", response.Headers.Location?.ToString());
        Assert.Empty(Factory.RatingDL.Ratings);
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Home", HttpStatusCode.OK)]
    [InlineData("School", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_IsServedOnlyOnDevelopmentMachines(string environment, HttpStatusCode expectedStatus)
    {
        using var client = CreateClient(builder => builder.UseEnvironment(environment));

        var document = await client.GetAsync("/openapi/v1.json");
        var page = await client.GetAsync("/swagger/index.html");

        Assert.Equal(expectedStatus, document.StatusCode);
        Assert.Equal(expectedStatus, page.StatusCode);
    }

    // The same application with one more change on top of ShopApiFactory.
    private HttpClient CreateClient(Action<IWebHostBuilder> configure, WebApplicationFactoryClientOptions? options = null) =>
        Factory.WithWebHostBuilder(configure).CreateClient(options ?? ClientOptions);
}
