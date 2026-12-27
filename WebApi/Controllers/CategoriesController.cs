using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesServices _categoriesServices;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoriesServices categoriesServices, IMapper mapper)
        {
            _categoriesServices = categoriesServices;
            _mapper = mapper;
        }


        // GET: api/<CategoriesController>
        [HttpGet]
        public  async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
            IEnumerable<Category> categories =await _categoriesServices.GetCategories();
            IEnumerable<CategoryDTO> categoriesDTO=_mapper.Map<IEnumerable<CategoryDTO>>(categories);
            return Ok(categoriesDTO);
        }

    }
}
