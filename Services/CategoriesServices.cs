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
        public IEnumerable<Category> GetCategories()
        {
            return _categoriesRepository.GetCategories();
        }
    }
}
