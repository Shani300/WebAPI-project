using Entity;

namespace Repository
{
    public interface IProductsRepository
    {
        Task<List<Product>> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}