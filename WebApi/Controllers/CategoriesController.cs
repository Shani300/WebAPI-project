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
        private readonly ILogger _logger;

        public CategoriesController(ICategoriesServices categoriesServices,ILogger logger,IMapper mapper)
        {
            _categoriesServices = categoriesServices;
            _logger = logger;
            _mapper = mapper;
        }


        // GET: api/<CategoriesController>
        [HttpGet]
        public ActionResult<IEnumerable<CategoryDTO>> Get()
        {
            try
            {
                IEnumerable<Category> categories = _categoriesServices.GetCategories();
                IEnumerable<CategoryDTO> categoriesDTO=_mapper.Map<IEnumerable<CategoryDTO>>(categories);
                return Ok(categoriesDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
            }
            return StatusCode(500);
        }

    }
}
