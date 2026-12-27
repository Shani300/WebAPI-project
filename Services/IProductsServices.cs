using Entities;

namespace Services
{
    public interface IProductsServices
    {
        Task<(List<Product> Products, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
        Task<Product> GetProductById(int id);
    }
}