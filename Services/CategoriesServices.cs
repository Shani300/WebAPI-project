using Entity;
using Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly CategoriesRepository _categoriesRepository;
        //The assignment asks all functions to use async/await: return Task<IEnumerable<Category>> and await the repository call
        public IEnumerable<Category> GetCategories()
        {
            return _categoriesRepository.GetCategories();
        }
    }
}
