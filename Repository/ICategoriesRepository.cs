using Entity;

namespace Repository
{
    public interface ICategoriesRepository
    {
        //The assignment asks all functions to use async/await: return Task<IEnumerable<Category>> here too
        IEnumerable<Category> GetCategories();
    }
}