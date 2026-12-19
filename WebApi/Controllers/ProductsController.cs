using AutoMapper;
using Entity;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsServices _productsServices;
        private readonly ILogger<ProductsController> _logger;
        private readonly IMapper _mapper;

        public ProductsController(IProductsServices productsServices, ILogger<ProductsController> logger, IMapper mapper)
        {
            _productsServices= productsServices;
            _logger= logger;
            _mapper = mapper;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTOResponse>>> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice, [FromQuery] int?[] categoryIds)
        {
            IEnumerable<Product> products = await _productsServices.GetProducts(position, skip, desc, minPrice, maxPrice, categoryIds);
            IEnumerable<ProductDTOResponse> productDTO=_mapper.Map<IEnumerable<ProductDTOResponse>>(products);
            return Ok(productDTO);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

    }
}
