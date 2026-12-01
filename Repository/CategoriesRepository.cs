using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly MyShopContext _dbContext;

        public CategoriesRepository(MyShopContext dbContext)
        {
            _dbContext = dbContext;
        }

        //The assignment asks all functions to use async/await: return Task<IEnumerable<Category>> and await ToListAsync()
        public IEnumerable<Category> GetCategories()
        {
            return _dbContext.Categories.ToList();
        }
    }
}
