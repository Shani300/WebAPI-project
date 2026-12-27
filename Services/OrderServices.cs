using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class OrdersServices : IOrdersServices
    {
        private readonly IOrdersRepository _orderRepository;
        private readonly IProductsRepository _productsRepository;
        private readonly IUsersRepository _usersRepository;

        public OrdersServices(IOrdersRepository orderRepository, IProductsRepository productsRepository, IUsersRepository usersRepository)
        {
            _orderRepository = orderRepository;
            _productsRepository = productsRepository;
            _usersRepository = usersRepository;
        }

        public async Task<Order> AddOrder(Order order)
        {
            if (order.OrderItems.Count == 0 || order.OrderItems.Any(item => item.Quantity <= 0))
                return null;

            if (await _usersRepository.GetUserByID(order.UserId) == null)
                return null;

            List<int> productIds = order.OrderItems.Select(item => item.ProductId).Distinct().ToList();
            List<Product> products = await _productsRepository.GetProductsByIds(productIds);
            if (products.Count != productIds.Count)
                return null;

            Dictionary<int, decimal> pricesById = products.ToDictionary(product => product.Id, product => product.Price);
            order.OrderSum = order.OrderItems.Sum(item => pricesById[item.ProductId] * item.Quantity);
            order.Date = DateTime.Now;
            return await _orderRepository.AddOrder(order);
        }
        
        public async Task<Order> GetOrderById(int id)
        {
            return await _orderRepository.GetOrderById(id);
        }

    }
}
