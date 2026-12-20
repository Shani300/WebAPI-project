using Entity;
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

        // IRatingBL is injected here and not in the constructor, because the middleware is created only once
        // for the whole application, while Invoke runs for every request.
        public async Task Invoke(HttpContext httpContext, IRatingBL ratingBL)
        {
            HttpRequest request = httpContext.Request;

            Rating rating = new Rating
            {
                Host = request.Host.ToString(),
                Method = request.Method,
                Path = request.Path.ToString(),
                Referer = request.Headers.Referer.ToString(),
                UserAgent = request.Headers.UserAgent.ToString(),
                RecordDate = DateTime.Now
            };

            await ratingBL.AddRating(rating);
            await _next(httpContext);
        }
    }

    public static class RatingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRatingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RatingMiddleware>();
        }
    }
}
