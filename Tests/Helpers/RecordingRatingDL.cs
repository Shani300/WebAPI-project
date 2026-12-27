using System.Collections.Concurrent;
using Entities;
using Repository;

namespace WebApi.Tests.Helpers;

/// <summary>
/// Replaces RatingDL in the integration tests: keeps the ratings in memory instead of inserting them to SQL Server.
/// </summary>
public class RecordingRatingDL : IRatingDL
{
    private readonly ConcurrentQueue<Rating> _ratings = new();

    public IReadOnlyCollection<Rating> Ratings => _ratings;

    // When set, every insert fails with this exception, as when the database is down.
    public Exception? Failure { get; set; }

    public Task AddRating(Rating rating)
    {
        if (Failure != null)
            return Task.FromException(Failure);
        _ratings.Enqueue(rating);
        return Task.CompletedTask;
    }
}
