using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductsRepository : IProductsRepository
    {
        MyShopContext _dbContext;
        public ProductsRepository(MyShopContext myShopContext)
        {
            _dbContext = myShopContext;
        }

        public async Task<(List<Product> Products, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            var query = _dbContext.Products.Where(product =>
                (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
                .OrderBy(product => product.Price)
                .ThenBy(product => product.Id);

            int totalCount = await query.CountAsync();
            List<Product> products = await query.Skip((position - 1) * skip)
                    .Take(skip).Include(product => product.Category).ToListAsync();
            return (products, totalCount);
        }

        public async Task<List<Product>> GetProductsByIds(IEnumerable<int> productIds)
        {
            return await _dbContext.Products.Where(product => productIds.Contains(product.Id)).ToListAsync();
        }

        public async Task<Product> GetProductById(int id)
        {
            return await _dbContext.Products.Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);
        }
    }
}
