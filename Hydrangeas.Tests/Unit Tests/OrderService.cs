using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.Services;
using HydrangeaGarden.ViewModels;
using Moq;

namespace Hydrangeas.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IPlantRepository> _plantRepositoryMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _plantRepositoryMock = new Mock<IPlantRepository>();

        _orderService = new OrderService( _orderRepositoryMock.Object,  _plantRepositoryMock.Object);
    }

    private Plant CreatePlant(int id = 1, int stock = 10, decimal price = 250)
    {
        return new Plant
        {
            Id = id,
            Name = "Annabelle",
            Description = "Гортензія",
            Price = price,
            StockQuantity = stock,
            CategoryId = 1
        };
    }

    private CheckoutViewModel CreateCheckout()
    {
        return new CheckoutViewModel
        {
            CustomerName = "Тарас Шевченко",
            Phone = "+380501234567",
            Email = "test@gmail.com",
            DeliveryAddress = "м. Київ, вул. Хрещатик, 1",
            ContactPreference = "Email"
        };
    }

    // Позитивний тест - замовлення успішно створюється, зберігається, а залишки товарів оновлюються.
    [Fact]
    public async Task CreateOrderAsync_ValidOrder_SavesOrderAndUpdatesStock()
    {
        // Arrange
        var firstPlant = CreatePlant(id: 1, stock: 10, price: 250);
        var secondPlant = CreatePlant(id: 2, stock: 5, price: 300);
        secondPlant.Name = "Pink";

        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 },
            new CartItem { PlantId = 2, Quantity = 3 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(firstPlant);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(2)).ReturnsAsync(secondPlant);

        Order? savedOrder = null;

        _orderRepositoryMock.Setup(repository => repository.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order =>
            {
                order.Id = 1;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(1, result.OrderId);
        Assert.NotNull(savedOrder);

        Assert.Equal("user123", savedOrder.UserId);
        Assert.Equal("Тарас Шевченко", savedOrder.CustomerName);
        Assert.Equal("+380501234567", savedOrder.Phone);
        Assert.Equal("test@gmail.com", savedOrder.Email);
        Assert.Equal("м. Київ, вул. Хрещатик, 1", savedOrder.DeliveryAddress);

        Assert.Equal(1400, savedOrder.TotalAmount);
        Assert.Equal("Нове", savedOrder.Status);
        Assert.Equal("Email", savedOrder.ContactPreference);

        Assert.Equal(2, savedOrder.OrderItems.Count);

        Assert.Equal(8, firstPlant.StockQuantity);
        Assert.Equal(2, secondPlant.StockQuantity);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()),Times.Once);
    }

    // Негативний тест - замовлення не створюється, якщо кошик порожній.
    [Fact]
    public async Task CreateOrderAsync_EmptyCart_ReturnsError()
    {
        // Arrange
        var cartItems = new List<CartItem>();

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Ваш кошик порожній.", result.Error);

        _orderRepositoryMock.Verify( repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    // Негативний тест - передано нульову або від'ємну кількість.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5)]
    public async Task CreateOrderAsync_InvalidQuantity_ReturnsError(int quantity)
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = quantity }
        };

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Некоректна кількість товару.", result.Error);

        _plantRepositoryMock.Verify(repository => repository.GetPlantByIdAsync(It.IsAny<int>()), Times.Never);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    // Негативний тест - товар відсутній у базі даних.
    [Fact]
    public async Task CreateOrderAsync_PlantDoesNotExist_ReturnsError()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Один із товарів більше не доступний.", result.Error);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    // Негативний тест - складських залишків недостатньо.
    [Fact]
    public async Task CreateOrderAsync_InsufficientStock_ReturnsError()
    {
        // Arrange
        var plant = CreatePlant(stock: 2);

        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 3 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Недостатня кількість саджанців сорту Annabelle.", result.Error);

        Assert.Equal(2, plant.StockQuantity);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    // Позитивний тест - однакові товари об'єднуються при перевірці загальної кількості.
    [Fact]
    public async Task CreateOrderAsync_DuplicatePlantsWithinStock_CombinesQuantities()
    {
        // Arrange
        var plant = CreatePlant(stock: 10, price: 250);

        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 },
            new CartItem { PlantId = 1, Quantity = 3 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        Order? savedOrder = null;

        _orderRepositoryMock.Setup(repository => repository.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order =>
            {
                order.Id = 1;
                savedOrder = order;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(savedOrder);

        Assert.Equal(5, plant.StockQuantity);
        Assert.Equal(1250, savedOrder.TotalAmount);
        Assert.Equal(2, savedOrder.OrderItems.Count);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Once);
    }

    // Негативний тест - загальна кількість однакових товарів перевищує складські залишки.
    [Fact]
    public async Task CreateOrderAsync_DuplicatePlantsExceedStock_ReturnsError()
    {
        // Arrange
        var plant = CreatePlant(stock: 5);

        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 3 },
            new CartItem { PlantId = 1, Quantity = 3 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _orderService.CreateOrderAsync(cartItems, CreateCheckout(), "user123");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Недостатня кількість саджанців сорту Annabelle.", result.Error);

        Assert.Equal(5, plant.StockQuantity);

        _orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.IsAny<Order>()), Times.Never);
    }

    // Позитивний тест - повертається замовлення з відповідним ідентифікатором та користувачем.
    [Fact]
    public async Task GetOrderByIdAsync_ExistingOrder_ReturnsOrder()
    {
        // Arrange
        var order = new Order
        {
            Id = 1,
            CustomerName = "Тарас Шевченко",
            TotalAmount = 500,
            UserId = "user123"
        };

        _orderRepositoryMock.Setup(repository => repository.GetOrderByIdAsync(1, "user123")).ReturnsAsync(order);

        // Act
        var result = await _orderService.GetOrderByIdAsync(1, "user123");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Тарас Шевченко", result.CustomerName);
        Assert.Equal(500, result.TotalAmount);
        Assert.Equal("user123", result.UserId);

        _orderRepositoryMock.Verify(repository => repository.GetOrderByIdAsync(1, "user123"), Times.Once);
    }

    // Негативний тест - повертається null, якщо замовлення не знайдено.
    [Fact]
    public async Task GetOrderByIdAsync_OrderDoesNotExist_ReturnsNull()
    {
        // Arrange
        _orderRepositoryMock.Setup(repository => repository.GetOrderByIdAsync(100, "user123")).ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.GetOrderByIdAsync(100, "user123");

        // Assert
        Assert.Null(result);

        _orderRepositoryMock.Verify(repository => repository.GetOrderByIdAsync(100, "user123"), Times.Once);
    }

    // Позитивний тест - повертається список замовлень користувача.
    [Fact]
    public async Task GetOrdersByUserIdAsync_ExistingOrders_ReturnsOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                CustomerName = "Тарас Шевченко",
                TotalAmount = 500,
                UserId = "user123"
            },
            new Order
            {
                Id = 2,
                CustomerName = "Тарас Шевченко",
                TotalAmount = 750,
                UserId = "user123"
            }
        };

        _orderRepositoryMock.Setup(repository => repository.GetOrdersByUserIdAsync("user123")).ReturnsAsync(orders);

        // Act
        var result = await _orderService.GetOrdersByUserIdAsync("user123");

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        Assert.All(result, order => Assert.Equal("user123", order.UserId));

        _orderRepositoryMock.Verify(repository => repository.GetOrdersByUserIdAsync("user123"),Times.Once);
    }

    // Негативний тест - користувач не має замовлень
    [Fact]
    public async Task GetOrdersByUserIdAsync_NoOrders_ReturnsEmptyList()
    {
        // Arrange
        _orderRepositoryMock.Setup(repository => repository.GetOrdersByUserIdAsync("user123")).ReturnsAsync(new List<Order>());

        // Act
        var result = await _orderService.GetOrdersByUserIdAsync("user123");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);

        _orderRepositoryMock.Verify(repository => repository.GetOrdersByUserIdAsync("user123"), Times.Once);
    }
}
