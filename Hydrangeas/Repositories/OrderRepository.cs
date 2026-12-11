using HydrangeaGarden.Data;
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HydrangeaGarden.Repositories;
public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddOrderAsync(Order order)
    {
        await using var transaction =await _context.Database.BeginTransactionAsync();

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string userId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Plant)
            .FirstOrDefaultAsync(o =>o.Id == id && o.UserId == userId);
    }

    public async Task<List<Order>> GetOrdersByUserIdAsync(string userId)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Plant)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}
