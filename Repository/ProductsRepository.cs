using Entity;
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

        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<List<Product>> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            var query = _dbContext.Products.Where(product =>
                (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
                .OrderBy(product => product.Price);

            List<Product> products = await query.Skip((position - 1) * skip)
                    .Take(skip).Include(product => product.Category).ToListAsync();
            return products;

        }
    }
}
