using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.Services;
using Moq;

namespace Hydrangeas.Tests.Services;

public class AccountServiceTests
{
    // Позитивний тест - успішна реєстрація нового користувача
    [Fact]
    public async Task RegisterAsync_NewUser_ReturnsTrue()
    {
        // Arrange
        var mockRepository = new Mock<IUserRepository>();
        User? addedUser = null;

        mockRepository.Setup(r => r.GetByEmailAsync("test@gmail.com")).ReturnsAsync((User?)null);

        mockRepository.Setup(r => r.AddUserAsync(It.IsAny<User>())).Callback<User>(user => addedUser = user).Returns(Task.CompletedTask);

        var service = new AccountService(mockRepository.Object);

        // Act
        bool result = await service.RegisterAsync(" Test User ","TEST@gmail.com","password123");

        // Assert
        Assert.True(result);
        Assert.NotNull(addedUser);
        Assert.Equal("Test User", addedUser.FullName);
        Assert.Equal("test@gmail.com", addedUser.Email);

        Assert.True(BCrypt.Net.BCrypt.Verify("password123", addedUser.PasswordHash));

        mockRepository.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Once);
    }

    // Негативний тест - неуспішна реєстрація користувача з існуючою поштою
    [Fact]
    public async Task RegisterAsync_ExistingEmail_ReturnsFalse()
    {
        // Arrange
        var existingUser = new User
        {
            FullName = "Existing User",
            Email = "test@gmail.com",
            PasswordHash = "hash"
        };

        var mockRepository = new Mock<IUserRepository>();

        mockRepository.Setup(r => r.GetByEmailAsync("test@gmail.com")).ReturnsAsync(existingUser);

        var service = new AccountService(mockRepository.Object);

        // Act
        bool result = await service.RegisterAsync(
            "New User",
            "test@gmail.com",
            "password123");

        // Assert
        Assert.False(result);

        mockRepository.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Never);
    }

    // Позитивний тест - успішна авторизація з правильним паролем
    [Fact]
    public async Task LoginAsync_CorrectPassword_ReturnsUser()
    {
        // Arrange
        var user = new User
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
        };

        var mockRepository = new Mock<IUserRepository>();

        mockRepository.Setup(r => r.GetByEmailAsync("test@gmail.com")).ReturnsAsync(user);

        var service = new AccountService(mockRepository.Object);

        // Act
        var result = await service.LoginAsync("TEST@gmail.com","password123");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@gmail.com", result.Email);
    }

    // Негативний тест - еуспішна авторизація з неправильним паролем
    [Fact]
    public async Task LoginAsync_IncorrectPassword_ReturnsNull()
    {
        // Arrange
        var user = new User
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
        };

        var mockRepository = new Mock<IUserRepository>();

        mockRepository.Setup(r => r.GetByEmailAsync("test@gmail.com")).ReturnsAsync(user);

        var service = new AccountService(mockRepository.Object);

        // Act
        var result = await service.LoginAsync("test@gmail.com","wrongpassword");

        // Assert
        Assert.Null(result);
    }
}
