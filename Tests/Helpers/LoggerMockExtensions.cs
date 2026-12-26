using Microsoft.Extensions.Logging;
using Moq;

namespace WebApi.Tests.Helpers;

public static class LoggerMockExtensions
{
    /// <summary>
    /// LogError/LogInformation are extension methods, so Moq can only see the underlying ILogger.Log call.
    /// </summary>
    public static void VerifyLogged<T>(this Mock<ILogger<T>> logger, LogLevel level, Times times) =>
        logger.Verify(
            log => log.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((state, type) => true),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times);
}
