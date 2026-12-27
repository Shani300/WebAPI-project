using Entities;

namespace Services
{
    public interface ICategoriesServices
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}