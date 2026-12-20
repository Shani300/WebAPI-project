using Entity;

namespace Services
{
    public interface IRatingBL
    {
        Task AddRating(Rating rating);
    }
}