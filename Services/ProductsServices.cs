using Entities;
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

        public async Task<(List<Product> Products, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            return await _productsRepository.GetProducts(position, skip, desc, minPrice, maxPrice, categoryIds);

        }

        public async Task<Product> GetProductById(int id)
        {
            return await _productsRepository.GetProductById(id);
        }
    }
}
