using HydrangeaGarden.Models;

namespace HydrangeaGarden.Repositories.Interfaces;
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task AddUserAsync(User user);
}