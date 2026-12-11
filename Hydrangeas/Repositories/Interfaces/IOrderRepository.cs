using HydrangeaGarden.Models;

namespace HydrangeaGarden.Repositories.Interfaces;
public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    Task<Order?> GetOrderByIdAsync(int id, string userId);
    Task<List<Order>> GetOrdersByUserIdAsync(string userId);
}
