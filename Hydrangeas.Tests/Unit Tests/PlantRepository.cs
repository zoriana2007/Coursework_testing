using HydrangeaGarden.Data;
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hydrangeas.Tests.Repositories;

public class PlantRepositoryTests
{
    private static Plant CreatePlant( string name, decimal price, int categoryId, int stockQuantity = 5)
    {
        return new Plant
        {
            Name = name,
            Description = "Test plant description",
            Price = price,
            StockQuantity = stockQuantity,
            CategoryId = categoryId
        };
    }

    private async Task<(SqliteConnection connection, ApplicationDbContext context)> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;

        var context = new ApplicationDbContext(options);

        await context.Database.EnsureCreatedAsync();

        context.Plants.RemoveRange(await context.Plants.ToListAsync());

        await context.SaveChangesAsync();

        return (connection, context);
    }

    //Позитивний тест - за назвою рослини знаходяться відповідні записи.
    [Fact]
    public async Task GetPlantsAsync_ExistingSearch_ReturnsMatchingPlants()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            context.Plants.AddRange(
                new Plant
                {
                    Name = "Hydrangea Annabelle",
                    Description = "White flowers",
                    Price = 400,
                    StockQuantity = 10,
                    CategoryId = category.Id
                },
                new Plant
                {
                    Name = "Hydrangea Pinky Winky",
                    Description = "Pink flowers",
                    Price = 500,
                    StockQuantity = 5,
                    CategoryId = category.Id
                });

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync("Annabelle", null, null);

            // Assert
            Assert.Equal(1, result.Count);
            Assert.Equal("Hydrangea Annabelle", result[0].Name);
        }
    }

    // Негативний тест - яккщо рослин із такою назвою немає, повертається порожній список.
    [Fact]
    public async Task GetPlantsAsync_NonExistingSearch_ReturnsEmptyList()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync("NonExistingPlant", null, null);

            // Assert
            Assert.Empty(result);
        }
    }

    //Позитивний тест - повертаються рослини лише вибраної категорії.
    [Fact]
    public async Task GetPlantsAsync_ExistingCategory_ReturnsPlantsFromCategory()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var categories = await context.Categories.OrderBy(c => c.Id).Take(2).ToListAsync();

            context.Plants.AddRange(
                new Plant
                {
                    Name = "Plant One",
                    Description = "First plant",
                    Price = 300,
                    StockQuantity = 5,
                    CategoryId = categories[0].Id
                },
                new Plant
                {
                    Name = "Plant Two",
                    Description = "Second plant",
                    Price = 400,
                    StockQuantity = 5,
                    CategoryId = categories[1].Id
                });

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync(null, categories[0].Id, null);

            // Assert
            Assert.Equal(1, result.Count);
            Assert.Equal(categories[0].Id, result[0].CategoryId);
        }
    }

    // Негативний тест - якщо в категорії немає рослин, повертається порожній список.
    [Fact]
    public async Task GetPlantsAsync_CategoryWithoutPlants_ReturnsEmptyList()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();
            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync(null, category.Id, null);

            // Assert
            Assert.Empty(result);
        }
    }

    // Позитивний тест - рослини сортуються за ціною від меншої до більшої.
    [Fact]
    public async Task GetPlantsAsync_PriceAscending_ReturnsPlantsOrderedByPrice()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            context.Plants.AddRange(
                CreatePlant("Plant A", 600, category.Id),
                CreatePlant("Plant B", 300, category.Id),
                CreatePlant("Plant C", 450, category.Id));

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync( null, null, "price_asc");

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal(300, result[0].Price);
            Assert.Equal(450, result[1].Price);
            Assert.Equal(600, result[2].Price);
        }
    }

    // Позитивний тест - рослини сортуються за ціною від більшої до меншої.
    [Fact]
    public async Task GetPlantsAsync_PriceDescending_ReturnsPlantsOrderedByPrice()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            context.Plants.AddRange(
                CreatePlant("Plant A", 300, category.Id),
                CreatePlant("Plant B", 600, category.Id),
                CreatePlant("Plant C", 450, category.Id));

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync(null, null, "price_desc");

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal(600, result[0].Price);
            Assert.Equal(450, result[1].Price);
            Assert.Equal(300, result[2].Price);
        }
    }

    // Позитивний тест - категорії повертаються в алфавітному порядку за назвою.
    [Fact]
    public async Task GetCategoriesAsync_ReturnsCategoriesOrderedByName()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            context.Categories.AddRange(
                new Category { Name = "Волотисті тестові" },
                new Category { Name = "Деревоподібні тестові" });

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetCategoriesAsync();

            // Assert
            var names = result.Select(c => c.Name).ToList();
            var expected = names.OrderBy(n => n).ToList();

            Assert.Equal(expected, names);
        }
    }

    // Негативний тест - якщо категорій немає, повертається порожній список.
    [Fact]
    public async Task GetCategoriesAsync_NoCategories_ReturnsEmptyList()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            context.Categories.RemoveRange(await context.Categories.ToListAsync());

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetCategoriesAsync();

            // Assert
            Assert.Empty(result);
        }
    }

    // Позитивний тест - одночасно застосовуються пошук за назвою та фільтр категорії.
    [Fact]
    public async Task GetPlantsAsync_SearchAndCategory_ReturnsMatchingPlants()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var categories = await context.Categories.OrderBy(c => c.Id).Take(2).ToListAsync();

            context.Plants.AddRange(
                CreatePlant("Hydrangea Annabelle", 400, categories[0].Id),
                CreatePlant("Hydrangea Pinky Winky", 500, categories[1].Id),
                CreatePlant("Rose Red", 300, categories[0].Id));

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantsAsync("Hydrangea", categories[0].Id, null);

            // Assert
            Assert.Equal(1, result.Count);
            Assert.Equal("Hydrangea Annabelle", result[0].Name);
            Assert.Equal(categories[0].Id, result[0].CategoryId);
        }
    }

    // Позитивний тест - тримання рослини за існуючим ID
    [Fact]
    public async Task GetPlantByIdAsync_ExistingId_ReturnsPlant()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            var plant = CreatePlant("Hydrangea Annabelle", 400, category.Id);

            context.Plants.Add(plant);
            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantByIdAsync(plant.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(plant.Id, result.Id);
            Assert.Equal(plant.Name, result.Name);
            Assert.NotNull(result.Category);
        }
    }

    //Негативний тест - рослини з таким ID немає, повертається null
    [Fact]
    public async Task GetPlantByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantByIdAsync(999);

            // Assert
            Assert.Null(result);
        }
    }

    // Позитивний тест - відгуки повертаються у порядку від найновішого до найстарішого, разом із даними користувачів.
    [Fact]
    public async Task GetPlantReviewsAsync_ExistingReviews_ReturnsReviewsOrderedByDate()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            var plant = CreatePlant("Test Plant", 400, category.Id);

            var user = new User
            {
                Id = "test-user",
                FullName = "Test User",
                Email = "test@example.com",
                PasswordHash = "test-hash"
            };

            context.Plants.Add(plant);
            context.Users.Add(user);
            await context.SaveChangesAsync();

            context.Reviews.AddRange(
                new Review
                {
                    PlantId = plant.Id,
                    UserId = user.Id,
                    Rating = 4,
                    Comment = "Older review",
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Review
                {
                    PlantId = plant.Id,
                    UserId = user.Id,
                    Rating = 5,
                    Comment = "Newer review",
                    CreatedAt = new DateTime(2026, 2, 1)
                });

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantReviewsAsync(plant.Id);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Newer review", result[0].Comment);
            Assert.Equal("Older review", result[1].Comment);
            Assert.NotNull(result[0].User);
        }
    }

    // Негативний тест - для рослини немає відгуків, повертається порожній список.
    [Fact]
    public async Task GetPlantReviewsAsync_NoReviews_ReturnsEmptyList()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPlantReviewsAsync(999);

            // Assert
            Assert.Empty(result);
        }
    }

    //Позитивний тест - повертаються три рослини з наявним запасом, відсортовані за ID.
    [Fact]
    public async Task GetPopularPlantsAsync_ExistingInStockPlants_ReturnsThreePlants()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            context.Plants.AddRange(
                CreatePlant("Plant A", 300, category.Id, 5),
                CreatePlant("Plant B", 400, category.Id, 3),
                CreatePlant("Plant C", 500, category.Id, 2),
                CreatePlant("Plant D", 600, category.Id, 1),
                CreatePlant("Plant E", 700, category.Id, 0));

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPopularPlantsAsync();

            // Assert
            Assert.Equal(3, result.Count);
            Assert.All(result, plant => Assert.True(plant.StockQuantity > 0));

            Assert.True(result[0].Id < result[1].Id);
            Assert.True(result[1].Id < result[2].Id);
        }
    }

    //Негативний тест -  немає рослин у наявності, повертається порожній список.
    [Fact]
    public async Task GetPopularPlantsAsync_NoPlantsInStock_ReturnsEmptyList()
    {
        // Arrange
        var (connection, context) = await CreateDatabaseAsync();
        using (connection)
        using (context)
        {
            var category = await context.Categories.FirstAsync();

            context.Plants.AddRange(
                CreatePlant("Plant A", 300, category.Id, 0),
                CreatePlant("Plant B", 400, category.Id, 0));

            await context.SaveChangesAsync();

            var repository = new PlantRepository(context);

            // Act
            var result = await repository.GetPopularPlantsAsync();

            // Assert
            Assert.Empty(result);
        }
    }
}
