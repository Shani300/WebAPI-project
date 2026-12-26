using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Moq;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Middleware;

public class ErrorHandlingMiddlewareTests
{
    private readonly Mock<ILogger<ErrorHandlingMiddleware>> _logger = new();
    private readonly DefaultHttpContext _context = new();

    [Fact]
    public async Task Invoke_NextSucceeds_StatusIsUnchangedAndNothingLogged()
    {
        var middleware = new ErrorHandlingMiddleware(context =>
        {
            context.Response.StatusCode = StatusCodes.Status201Created;
            return Task.CompletedTask;
        });

        await middleware.Invoke(_context, _logger.Object);

        Assert.Equal(StatusCodes.Status201Created, _context.Response.StatusCode);
        _logger.VerifyLogged(LogLevel.Error, Times.Never());
    }

    [Fact]
    public async Task Invoke_NextThrows_Returns500AndLogsError()
    {
        var middleware = new ErrorHandlingMiddleware(context => throw new InvalidOperationException());

        await middleware.Invoke(_context, _logger.Object);

        Assert.Equal(StatusCodes.Status500InternalServerError, _context.Response.StatusCode);
        _logger.VerifyLogged(LogLevel.Error, Times.Once());
    }

    [Fact]
    public async Task Invoke_NextThrowsAsync_Returns500()
    {
        var middleware = new ErrorHandlingMiddleware(async context =>
        {
            await Task.Yield();
            throw new InvalidOperationException();
        });

        await middleware.Invoke(_context, _logger.Object);

        Assert.Equal(StatusCodes.Status500InternalServerError, _context.Response.StatusCode);
    }

    [Fact]
    public async Task Invoke_NextThrows_ClearsHeadersSetBeforeTheException()
    {
        var middleware = new ErrorHandlingMiddleware(context =>
        {
            context.Response.Headers["X-Test"] = "value";
            throw new InvalidOperationException();
        });

        await middleware.Invoke(_context, _logger.Object);

        Assert.False(_context.Response.Headers.ContainsKey("X-Test"));
    }

    [Fact]
    public async Task Invoke_NextThrowsAfterResponseStarted_LogsAndRethrows()
    {
        _context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());
        var middleware = new ErrorHandlingMiddleware(context => throw new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.Invoke(_context, _logger.Object));

        _logger.VerifyLogged(LogLevel.Error, Times.Once());
    }

    // Stands in for a response whose status and headers were already sent, as Kestrel reports it.
    private class StartedResponseFeature : HttpResponseFeature
    {
        public override bool HasStarted => true;
    }
}
