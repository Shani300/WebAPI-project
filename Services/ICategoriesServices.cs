using Entity;

namespace Services
{
    public interface ICategoriesServices
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}