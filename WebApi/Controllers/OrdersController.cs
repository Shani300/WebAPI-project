using AutoMapper;
using Entities;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;


namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersServices _ordersServices;
        private readonly IMapper _mapper;


        public OrdersController(IOrdersServices ordersServices,IMapper mapper)
        {
            _ordersServices = ordersServices;
            _mapper=mapper;
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order=await _ordersServices.GetOrderById(id);
            if (order == null)
                return NotFound();
            OrderDTOResponse orderDTO= _mapper.Map<OrderDTOResponse>(order);
            return Ok(orderDTO);
        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTO)
        {
            if (orderDTO.OrderItems == null || orderDTO.OrderItems.Any(item => item == null))
                return BadRequest();
            Order order = _mapper.Map<Order>(orderDTO);
            Order createdOrder = await _ordersServices.AddOrder(order);
            if (createdOrder == null)
                return BadRequest("Unknown user or product");
            OrderDTOResponse response = _mapper.Map<OrderDTOResponse>(createdOrder);
            return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
        }
    }
}
