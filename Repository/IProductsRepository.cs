using Entities;

namespace Repository
{
    public interface IProductsRepository
    {
        Task<(List<Product> Products, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
        Task<List<Product>> GetProductsByIds(IEnumerable<int> productIds);
        Task<Product> GetProductById(int id);
    }
}