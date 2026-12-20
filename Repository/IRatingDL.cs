using Entity;

namespace Repository
{
    public interface IRatingDL
    {
        public Task AddRating(Rating rating);
    }
}