using Entities;
using Microsoft.EntityFrameworkCore;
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
            return await GetOrderById(order.Id);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _dbContext.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
