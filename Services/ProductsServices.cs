using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class ProductsServices : IProductsServices
    {
        private readonly IProductsRepository _productsRepository;

        public ProductsServices(IProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }

        public async Task<(List<Product> Items, int TotalCount)> getProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            return await _productsRepository.getProducts(position, skip, desc, minPrice, maxPrice, categoryIds);

        }
    }
}
