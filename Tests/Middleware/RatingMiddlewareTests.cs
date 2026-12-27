using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Services;
using WebApi.Tests.Helpers;

namespace WebApi.Tests.Middleware;

public class RatingMiddlewareTests
{
    private readonly Mock<IRatingBL> _ratingBL = new();
    private readonly Mock<ILogger<RatingMiddleware>> _logger = new();
    private readonly DefaultHttpContext _context = new();
    private Rating? _savedRating;
    private int _nextCalls;

    public RatingMiddlewareTests()
    {
        _ratingBL.Setup(rating => rating.AddRating(It.IsAny<Rating>()))
            .Callback((Rating rating) => _savedRating = rating)
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task Invoke_RecordsRequestDetails()
    {
        _context.Request.Host = new HostString("localhost:5058");
        _context.Request.Method = HttpMethods.Post;
        _context.Request.Path = "/api/users/login";
        _context.Request.Headers.Referer = "http://localhost:5058/index.html";
        _context.Request.Headers.UserAgent = "TestBrowser/1.0";
        var before = DateTime.Now;

        await CreateMiddleware().Invoke(_context, _ratingBL.Object, _logger.Object);

        Assert.NotNull(_savedRating);
        Assert.Equal("localhost:5058", _savedRating.Host);
        Assert.Equal("POST", _savedRating.Method);
        Assert.Equal("/api/users/login", _savedRating.Path);
        Assert.Equal("http://localhost:5058/index.html", _savedRating.Referer);
        Assert.Equal("TestBrowser/1.0", _savedRating.UserAgent);
        Assert.NotNull(_savedRating.RecordDate);
        Assert.InRange(_savedRating.RecordDate.Value, before, DateTime.Now);
    }

    [Fact]
    public async Task Invoke_MissingRefererAndUserAgent_RecordsEmptyStrings()
    {
        await CreateMiddleware().Invoke(_context, _ratingBL.Object, _logger.Object);

        Assert.NotNull(_savedRating);
        Assert.Equal("", _savedRating.Referer);
        Assert.Equal("", _savedRating.UserAgent);
    }

    [Fact]
    public async Task Invoke_CallsNextOnce()
    {
        await CreateMiddleware().Invoke(_context, _ratingBL.Object, _logger.Object);

        Assert.Equal(1, _nextCalls);
    }

    [Fact]
    public async Task Invoke_SavesRatingBeforeCallingNext()
    {
        bool ratingSavedBeforeNext = false;
        var middleware = new RatingMiddleware(context =>
        {
            ratingSavedBeforeNext = _savedRating != null;
            return Task.CompletedTask;
        });

        await middleware.Invoke(_context, _ratingBL.Object, _logger.Object);

        Assert.True(ratingSavedBeforeNext);
    }

    [Fact]
    public async Task Invoke_AddRatingThrows_LogsErrorAndCallsNext()
    {
        _ratingBL.Setup(rating => rating.AddRating(It.IsAny<Rating>())).ThrowsAsync(new InvalidOperationException());

        await CreateMiddleware().Invoke(_context, _ratingBL.Object, _logger.Object);

        Assert.Equal(1, _nextCalls);
        _logger.VerifyLogged(LogLevel.Error, Times.Once());
    }

    [Fact]
    public async Task Invoke_AddRatingSucceeds_NothingLogged()
    {
        await CreateMiddleware().Invoke(_context, _ratingBL.Object, _logger.Object);

        _logger.VerifyLogged(LogLevel.Error, Times.Never());
    }

    private RatingMiddleware CreateMiddleware() => new(context =>
    {
        _nextCalls++;
        return Task.CompletedTask;
    });
}
