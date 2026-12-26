using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Builds a mapper from the real AutoMapping profile, so controller tests also cover the mappings.
/// </summary>
public static class TestMapper
{
    // AutoMapper 15+ needs a logger factory; tests discard its log messages, including the missing-license warning.
    public static MapperConfiguration CreateConfiguration() =>
        new(config => config.AddProfile<AutoMapping>(), NullLoggerFactory.Instance);

    public static IMapper Create() => CreateConfiguration().CreateMapper();
}
