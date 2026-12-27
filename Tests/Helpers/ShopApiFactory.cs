using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Repository;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Runs the real Program.cs in memory. Only what leaves the process is replaced:
/// the database, the RATING insert, and the logging providers.
/// </summary>
public class ShopApiFactory : WebApplicationFactory<Program>
{
    private const string TestingEnvironment = "Testing";

    private readonly DbContextOptions<MyShopContext> _dbOptions = TestDb.CreateOptions();

    public RecordingRatingDL RatingDL { get; } = new();

    // A new context on the same database that the API uses, for seeding and for checking what was saved.
    public MyShopContext CreateDbContext() => new(_dbOptions);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(TestingEnvironment);
        builder.ConfigureTestServices(services =>
        {
            services.Replace(ServiceDescriptor.Singleton(_dbOptions));
            services.Replace(ServiceDescriptor.Singleton<IRatingDL>(RatingDL));
            // NLog writes to c:\tmp and can send mail, which tests must not do.
            services.RemoveAll<ILoggerProvider>();
        });
    }
}
