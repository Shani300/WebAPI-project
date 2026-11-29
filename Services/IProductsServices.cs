using Entity;

namespace Services
{
    public interface IProductsServices
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}