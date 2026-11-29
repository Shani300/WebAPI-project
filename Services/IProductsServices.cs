using Entity;

namespace Services
{
    public interface IProductsServices
    {
        Task<(List<Product> Items, int TotalCount)> getProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}