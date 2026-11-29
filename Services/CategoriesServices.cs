using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly CategoriesRepository _categoriesRepository;
        public async Task<IEnumerable<ICategoriesServices>> GetCategories()
        {
            return await _categoriesRepository.GetCategories();
        }
    }
}
