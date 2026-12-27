using Entities;

namespace Services
{
    public interface IRatingBL
    {
        Task AddRating(Rating rating);
    }
}