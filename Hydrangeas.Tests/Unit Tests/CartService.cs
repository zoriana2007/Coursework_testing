using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.Services;
using Moq;

namespace Hydrangeas.Tests.Services;

public class CartServiceTests
{
    private readonly Mock<IPlantRepository> _plantRepositoryMock;

    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _plantRepositoryMock = new Mock<IPlantRepository>();
        _cartService = new CartService(_plantRepositoryMock.Object);
    }

    private Plant CreatePlant(int id = 1, int stock = 10)
    {
        return new Plant
        {
            Id = id,
            Name = "Hydrangea Annabelle",
            Description = "Біла гортензія",
            Price = 250,
            StockQuantity = stock,
            CategoryId = 1
        };
    }

    //Позитивний тест - товар успішно додається до кошика за коректних даних.
    [Fact]
    public async Task AddToCartAsync_ValidData_AddsNewItem()
    {
        // Arrange
        var cartItems = new List<CartItem>();
        var plant = CreatePlant();

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 2);

        // Assert
        Assert.True(result);
        Assert.Equal(1, cartItems.Count);
        Assert.Equal(1, cartItems[0].PlantId);
        Assert.Equal(2, cartItems[0].Quantity);
    }

    //Негативний тест - додавання товару, якого немає в базі даних.
    [Fact]
    public async Task AddToCartAsync_PlantDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>();

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 2);

        // Assert
        Assert.False(result);
        Assert.Empty(cartItems);
    }

    //Позитивний тест - кількість товару в кошику збільшується.
    [Fact]
    public async Task AddToCartAsync_ExistingItem_IncreasesQuantity()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        var plant = CreatePlant();

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 3);

        // Assert
        Assert.True(result);
        Assert.Equal(1, cartItems.Count);
        Assert.Equal(5, cartItems[0].Quantity);
    }

    //Негативний тест - загальна кількість після додавання перевищує складські залишки.
    [Fact]
    public async Task AddToCartAsync_ExistingQuantityPlusNewQuantityExceedsStock_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 4 }
        };

        var plant = CreatePlant(stock: 5);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 2);

        // Assert
        Assert.False(result);
        Assert.Equal(1, cartItems.Count);
        Assert.Equal(4, cartItems[0].Quantity);
    }

    //Негативний тест - передано нульову або від'ємну кількість.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5)]
    public async Task AddToCartAsync_InvalidQuantity_ReturnsFalse(int quantity)
    {
        // Arrange
        var cartItems = new List<CartItem>();

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, quantity);

        // Assert
        Assert.False(result);
        Assert.Empty(cartItems);

        _plantRepositoryMock.Verify(repository => repository.GetPlantByIdAsync(It.IsAny<int>()), Times.Never);
    }

    ////Негативний тест - товар відсутній на складі.
    [Fact]
    public async Task AddToCartAsync_PlantIsOutOfStock_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>();
        var plant = CreatePlant(stock: 0);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 1);

        // Assert
        Assert.False(result);
        Assert.Empty(cartItems);
    }

    //Негативний тест - запитана кількість перевищує залишки.
    [Fact]
    public async Task AddToCartAsync_QuantityExceedsStock_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>();
        var plant = CreatePlant(stock: 5);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.AddToCartAsync(cartItems, 1, 6);

        // Assert
        Assert.False(result);
        Assert.Empty(cartItems);
    }

    //Позитивний тест - кількість товару успішно змінюється
    [Fact]
    public async Task UpdateQuantityAsync_ValidQuantity_UpdatesItem()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        var plant = CreatePlant(stock: 10);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.UpdateQuantityAsync(cartItems, 1, 5);

        // Assert
        Assert.True(result);
        Assert.Equal(5, cartItems[0].Quantity);
    }

    //Негативний тест - спроба змінити кількість товару, якого немає в кошику.
    [Fact]
    public async Task UpdateQuantityAsync_ItemDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>();

        // Act
        var result = await _cartService.UpdateQuantityAsync(cartItems, 1, 3);

        // Assert
        Assert.False(result);
        Assert.Empty(cartItems);

        _plantRepositoryMock.Verify(repository => repository.GetPlantByIdAsync(It.IsAny<int>()), Times.Never);
    }

    //Позитивний тест - товар видаляється з кошика після встановлення кількості 0.
    [Fact]
    public async Task UpdateQuantityAsync_ZeroQuantity_RemovesItem()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        // Act
        var result = await _cartService.UpdateQuantityAsync(cartItems, 1, 0);

        // Assert
        Assert.True(result);
        Assert.Empty(cartItems);

        _plantRepositoryMock.Verify(repository => repository.GetPlantByIdAsync(It.IsAny<int>()), Times.Never);
    }

    //Негативний тест - спроба встановити кількість, більшу за складські залишки.
    [Fact]
    public async Task UpdateQuantityAsync_QuantityExceedsStock_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        var plant = CreatePlant(stock: 5);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _cartService.UpdateQuantityAsync(cartItems, 1, 6);

        // Assert
        Assert.False(result);
        Assert.Equal(2, cartItems[0].Quantity);
    }

    //Негативний тест - товар не знайдено.
    [Fact]
    public async Task UpdateQuantityAsync_PlantDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _cartService.UpdateQuantityAsync(cartItems, 1, 3);

        // Assert
        Assert.False(result);
        Assert.Equal(2, cartItems[0].Quantity);
    }

    //Позитивний тест - кошик повертається з інформацією про товари.
    [Fact]
    public async Task GetCartAsync_ExistingPlants_ReturnsCartWithCorrectData()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 },
            new CartItem { PlantId = 2, Quantity = 3 }
        };

        var firstPlant = CreatePlant(id: 1);
        var secondPlant = new Plant
        {
            Id = 2,
            Name = "Hydrangea Pink",
            Description = "Рожева гортензія",
            Price = 300,
            StockQuantity = 8,
            CategoryId = 1
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(firstPlant);

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(2)).ReturnsAsync(secondPlant);

        // Act
        var result = await _cartService.GetCartAsync(cartItems);

        // Assert
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("Hydrangea Annabelle", result.Items[0].Name);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(250, result.Items[0].Price);

        Assert.Equal("Hydrangea Pink", result.Items[1].Name);
        Assert.Equal(3, result.Items[1].Quantity);
        Assert.Equal(300, result.Items[1].Price);

        Assert.Equal(1400, result.TotalAmount);
    }

    //Негативний тест - товар, якого більше немає в базі даних, пропускається під час формування кошика.
    [Fact]
    public async Task GetCartAsync_PlantDoesNotExist_SkipsItem()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 },
            new CartItem { PlantId = 2, Quantity = 1 }
        };

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(1)).ReturnsAsync(CreatePlant());

        _plantRepositoryMock.Setup(repository => repository.GetPlantByIdAsync(2)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _cartService.GetCartAsync(cartItems);

        // Assert
        Assert.Equal(1, result.Items.Count);
        Assert.Equal(1, result.Items[0].PlantId);
    }

    //Позитивний тест - товар успішно видаляється з кошика.
    [Fact]
    public void RemoveFromCart_ItemExists_RemovesItem()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 },
            new CartItem { PlantId = 2, Quantity = 3 }
        };

        // Act
        _cartService.RemoveFromCart(cartItems, 1);

        // Assert
        Assert.DoesNotContain(cartItems, item => item.PlantId == 1);
        Assert.Equal(2, cartItems[0].PlantId);
        Assert.Equal(3, cartItems[0].Quantity);
    }

    //Негативний тест - спроба видалити неіснуючий товар не змінює кошик.
    [Fact]
    public void RemoveFromCart_ItemDoesNotExist_DoesNotChangeCart()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { PlantId = 1, Quantity = 2 }
        };

        // Act
        _cartService.RemoveFromCart(cartItems, 5);

        // Assert
        Assert.Equal(1, cartItems.Count);
        Assert.Equal(1, cartItems[0].PlantId);
        Assert.Equal(2, cartItems[0].Quantity);
    }
}
