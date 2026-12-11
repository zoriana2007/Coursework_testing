using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;

namespace HydrangeaGarden.Services;

public class AccountService
{
    private readonly IUserRepository _userRepository;

    public AccountService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> RegisterAsync(string fullName, string email, string password)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (existingUser != null)
        {
            return false;
        }

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        await _userRepository.AddUserAsync(user);

        return true;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user == null)
        {
            return null;
        }

        bool passwordIsValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

        return passwordIsValid ? user : null;
    }
}
