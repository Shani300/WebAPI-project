using Entities;
using Repository;

namespace Services
{
    public class RatingBL : IRatingBL
    {
        private readonly IRatingDL _ratingDL;

        public RatingBL(IRatingDL ratingDL)
        {
            _ratingDL = ratingDL;
        }

        public async Task AddRating(Rating rating)
        {
            await _ratingDL.AddRating(rating);
        }
    }
}
