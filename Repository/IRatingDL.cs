using Entities;

namespace Repository
{
    public interface IRatingDL
    {
        public Task AddRating(Rating rating);
    }
}