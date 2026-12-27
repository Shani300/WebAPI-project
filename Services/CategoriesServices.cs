using Entities;
using Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly ICategoriesRepository _categoriesRepository;

        public CategoriesServices(ICategoriesRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _categoriesRepository.GetCategories();
        }
    }
}
