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
        private readonly ILogger _logger;

        public CategoriesController(ICategoriesServices categoriesServices,ILogger logger)
        {
            _categoriesServices = categoriesServices;
            _logger = logger;
        }


        // GET: api/<CategoriesController>
        [HttpGet]
        public ActionResult<IEnumerable<Category>> Get()
        {
            try
            {
                IEnumerable<Category> categories = _categoriesServices.GetCategories();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
            }
            return StatusCode(500);
        }

    }
}
