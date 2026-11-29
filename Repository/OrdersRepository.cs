using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrdersRepository:IOrdersRepository
    {
        readonly MyShopContext _dbContext;

        public OrdersRepository(MyShopContext myShopContext)
        {
            _dbContext = myShopContext;
        }

        public async Task<Order> AddOrder(Order order)
        {
            await _dbContext.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetOrderById(int id)
        {
            Order order = await _dbContext.Orders.FindAsync(id);
            return order;
        }
    }
}
