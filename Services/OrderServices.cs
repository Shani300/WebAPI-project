using Entity;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class OrdersServices : IOrdersServices
    {
        private readonly IOrdersRepository _orderRepository;

        public OrdersServices(IOrdersRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Order> AddOrder(Order order)
        {
            order.Date = DateTime.Now;
            return await _orderRepository.AddOrder(order);
        }
        public async Task<Order> GetOrderById(int id)
        {
            return await _orderRepository.GetOrderById(id);
        }

    }
}
