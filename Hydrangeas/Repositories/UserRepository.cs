using HydrangeaGarden.Data;
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HydrangeaGarden.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
}