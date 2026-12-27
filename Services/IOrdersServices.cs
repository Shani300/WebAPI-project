using Entities;

namespace Services
{
    public interface IOrdersServices
    {
        Task<Order> AddOrder(Order order);
        Task<Order> GetOrderById(int id);
    }
}