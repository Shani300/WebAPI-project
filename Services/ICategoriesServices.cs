namespace Services
{
    public interface ICategoriesServices
    {
        Task<IEnumerable<ICategoriesServices>> GetCategories();
    }
}