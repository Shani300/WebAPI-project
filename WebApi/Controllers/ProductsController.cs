using AutoMapper;
using Entities;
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
        public async Task<ActionResult<ProductsPageDTOResponse>> Get([FromQuery] int position = 1, [FromQuery] int skip = 10,[FromQuery] string? desc = null, [FromQuery] int? minPrice = null, [FromQuery] int? maxPrice = null, [FromQuery] int?[]? categoryIds = null)
        {
            if (position < 1 || skip < 1)
                return BadRequest("position and skip must be at least 1");
            int?[] selectedCategoryIds = categoryIds?.Where(categoryId => categoryId != null).ToArray() ?? [];
            (List<Product> products, int totalCount) = await _productsServices.GetProducts(position, skip, desc, minPrice, maxPrice, selectedCategoryIds);
            IEnumerable<ProductDTOResponse> productsDTO = _mapper.Map<IEnumerable<ProductDTOResponse>>(products);
            return Ok(new ProductsPageDTOResponse(productsDTO, totalCount));
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTOResponse>> Get(int id)
        {
            Product product = await _productsServices.GetProductById(id);
            if(product==null)
                return NotFound();
            ProductDTOResponse productDTO = _mapper.Map<ProductDTOResponse>(product);
            return productDTO;
        }

    }
}
