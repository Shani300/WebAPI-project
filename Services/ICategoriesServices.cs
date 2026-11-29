using Entity;

namespace Services
{
    public interface ICategoriesServices
    {
        IEnumerable<Category> GetCategories();
    }
}