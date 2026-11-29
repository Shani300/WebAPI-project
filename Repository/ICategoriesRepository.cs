using Entity;

namespace Repository
{
    public interface ICategoriesRepository
    {
        IEnumerable<Category> GetCategories();
    }
}