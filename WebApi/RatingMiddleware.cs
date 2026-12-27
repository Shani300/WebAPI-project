using Entities;
using Services;

namespace WebApi
{
    public class RatingMiddleware
    {
        private readonly RequestDelegate _next;

        public RatingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // IRatingBL and the logger are injected here and not in the constructor, because the middleware is created
        // only once for the whole application, while Invoke runs for every request.
        public async Task Invoke(HttpContext httpContext, IRatingBL ratingBL, ILogger<RatingMiddleware> logger)
        {
            Rating rating = CreateRating(httpContext.Request);

            // Recording is secondary: a failure is logged instead of rethrown, so it never fails the request itself.
            try
            {
                await ratingBL.AddRating(rating);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to record request {Path}", rating.Path);
            }

            await _next(httpContext);
        }

        private static Rating CreateRating(HttpRequest request) => new Rating
        {
            Host = request.Host.ToString(),
            Method = request.Method,
            Path = request.Path.ToString(),
            Referer = request.Headers.Referer.ToString(),
            UserAgent = request.Headers.UserAgent.ToString(),
            RecordDate = DateTime.Now
        };
    }

    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
