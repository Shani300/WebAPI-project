using Microsoft.AspNetCore.Mvc;
using Services;
using Entity;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsServices _productsServices;
        private readonly ILogger _logger;
        public ProductsController(IProductsServices productsServices,ILogger logger)
        {
            _productsServices= productsServices;
            _logger= logger;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            //IEnumerable<Product> products = await _productsServices.GetProducts(position, skip, desc, minPrice, maxPrice, categoryIds);
            //if (products == null)
            //    return NoContent();
            return Ok(products);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

    }
}
