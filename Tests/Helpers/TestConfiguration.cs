using Microsoft.Extensions.Configuration;
using Services;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Builds an in-memory IConfiguration, so tests do not depend on the appsettings files.
/// </summary>
public static class TestConfiguration
{
    // Same value as PasswordPolicy:MinimumScore in appsettings.json.
    public const int DefaultMinimumScore = 3;

    public static IConfiguration WithMinimumScore(int minimumScore = DefaultMinimumScore) =>
        WithMinimumScoreValue(minimumScore.ToString());

    // null leaves the setting out, as when it is missing from appsettings.
    public static IConfiguration WithMinimumScoreValue(string? value)
    {
        var settings = new Dictionary<string, string?>();
        if (value != null)
            settings[PasswordStrength.MinimumScoreKey] = value;
        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }
}
