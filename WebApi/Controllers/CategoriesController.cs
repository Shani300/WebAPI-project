using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesServices _categoriesServices;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategoriesServices categoriesServices,ILogger<CategoriesController> logger,IMapper mapper)
        {
            _categoriesServices = categoriesServices;
            _logger = logger;
            _mapper = mapper;
        }


        // GET: api/<CategoriesController>
        [HttpGet]
        public  async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
            try
            {
                IEnumerable<Category> categories =await _categoriesServices.GetCategories();
                IEnumerable<CategoryDTO> categoriesDTO=_mapper.Map<IEnumerable<CategoryDTO>>(categories);
                return Ok(categoriesDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error accured while trying to get categories");
                return StatusCode(500);
            }
        }

    }
}
