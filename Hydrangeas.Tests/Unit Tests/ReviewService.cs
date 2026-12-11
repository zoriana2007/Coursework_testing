using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.Services;
using HydrangeaGarden.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Hydrangeas.Tests.Services;

public class ReviewServiceTests
{
    private readonly Mock<IReviewRepository> _reviewRepositoryMock;
    private readonly Mock<IWebHostEnvironment> _environmentMock;
    private readonly ReviewService _reviewService;

    private readonly string _testDirectory;

    public ReviewServiceTests()
    {
        _reviewRepositoryMock = new Mock<IReviewRepository>();
        _environmentMock = new Mock<IWebHostEnvironment>();

        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString()
        );

        _environmentMock.Setup(e => e.WebRootPath).Returns(_testDirectory);

        _reviewService = new ReviewService( _reviewRepositoryMock.Object, _environmentMock.Object);
    }

    //Пощитивний тест - відгук успішно створюється без фотографії.
    [Fact]
    public async Task CreateAsync_ValidDataWithoutPhoto_CreatesReview()
    {
        // Arrange
        var plant = new Plant
        {
            Id = 1,
            Name = "Hydrangea Annabelle"
        };

        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!"
        };

        Review? createdReview = null;

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        _reviewRepositoryMock.Setup(r => r.AddReviewAsync(It.IsAny<Review>())).Callback<Review>(review => createdReview = review).Returns(Task.CompletedTask);

        // Act
        var result = await _reviewService.CreateAsync(1, "user123", model);

        // Assert
        Assert.Null(result);

        Assert.NotNull(createdReview);
        Assert.Equal(1, createdReview.PlantId);
        Assert.Equal("user123", createdReview.UserId);
        Assert.Equal(5, createdReview.Rating);
        Assert.Equal("Чудова рослина!", createdReview.Comment);
        Assert.Null(createdReview.ImageUrl);
        Assert.True(createdReview.CreatedAt <= DateTime.UtcNow);

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()), Times.Once);
    }

    //Негативний тест - відгук не створюється для неіснуючої рослини.
    [Fact]
    public async Task CreateAsync_PlantDoesNotExist_ReturnsError()
    {
        // Arrange
        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!"
        };

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(99)).ReturnsAsync((Plant?)null);

        // Act
        var result = await _reviewService.CreateAsync(99, "user123", model);

        // Assert
        Assert.Equal("Товар не знайдено.", result);

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()), Times.Never);
    }

    //Позитивний тест - відгук успішно створюється та зберігає фотографію.
    [Fact]
    public async Task CreateAsync_ValidDataWithPhoto_CreatesReviewWithImage()
    {
        // Arrange
        var plant = new Plant
        {
            Id = 1,
            Name = "Hydrangea Annabelle"
        };

        var model = new ReviewViewModel
        {
            Rating = 4,
            Comment = "Гарна рослина!"
        };

        var photoContent = new byte[] { 1, 2, 3, 4 };

        using var stream = new MemoryStream(photoContent);

        model.Photo = new FormFile(
            stream,
            0,
            photoContent.Length,
            "Photo",
            "flower.jpg"
        )
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        Review? createdReview = null;

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        _reviewRepositoryMock.Setup(r => r.AddReviewAsync(It.IsAny<Review>())).Callback<Review>(review => createdReview = review).Returns(Task.CompletedTask);

        // Act
        var result = await _reviewService.CreateAsync(1, "user123", model);

        // Assert
        Assert.Null(result);

        Assert.NotNull(createdReview);
        Assert.NotNull(createdReview.ImageUrl);

        var savedFileName = Path.GetFileName(createdReview.ImageUrl);

        var savedFilePath = Path.Combine(
            _testDirectory,
            "images",
            "reviews",
            savedFileName
        );

        Assert.True(File.Exists(savedFilePath));

        Assert.Equal(photoContent, await File.ReadAllBytesAsync(savedFilePath));

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()), Times.Once);

        Directory.Delete(_testDirectory, true);
    }

    //Негативний тест - відгук не створюється з фотографією неправильного формату.
    [Theory]
    [InlineData("flower.gif")]
    [InlineData("flower.bmp")]
    [InlineData("flower.txt")]
    public async Task CreateAsync_InvalidPhoto_ReturnsError(string fileName)
    {
        // Arrange
        var plant = new Plant
        {
            Id = 1,
            Name = "Hydrangea Annabelle"
        };

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        var fileStream = new MemoryStream(new byte[] { 1, 2, 3 });

        var photo = new FormFile(
            fileStream,
            0,
            fileStream.Length,
            "Photo",
            fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!",
            Photo = photo
        };

        // Act
        var result = await _reviewService.CreateAsync(1, "user1", model);

        // Assert
        Assert.Equal( "Дозволені формати фотографій: JPG, JPEG, PNG, WEBP.", result);

        _reviewRepositoryMock.Verify(r => r.GetPlantByIdAsync(1), Times.Once);

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()), Times.Never);

        fileStream.Dispose();
    }

    // Позитивний тест - фотографія допустимого розміру приймається.
    [Fact]
    public async Task CreateAsync_PhotoAtMaximumSize_CreatesReviewWithImage()
    {
        // Arrange
        var plant = new Plant
        {
            Id = 1,
            Name = "Hydrangea Annabelle"
        };

        const int maxFileSize = 5 * 1024 * 1024;

        var photoContent = new byte[maxFileSize];

        using var stream = new MemoryStream(photoContent);

        var photo = new FormFile(
            stream,
            0,
            photoContent.Length,
            "Photo",
            "flower.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!",
            Photo = photo
        };

        Review? createdReview = null;

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        _reviewRepositoryMock.Setup(r => r.AddReviewAsync(It.IsAny<Review>())).Callback<Review>(review => createdReview = review).Returns(Task.CompletedTask);

        // Act
        var result = await _reviewService.CreateAsync(1, "user123", model);

        // Assert
        Assert.Null(result);

        Assert.NotNull(createdReview);
        Assert.NotNull(createdReview.ImageUrl);

        var savedFileName = Path.GetFileName(createdReview.ImageUrl);

        var savedFilePath = Path.Combine(
            _testDirectory,
            "images",
            "reviews",
            savedFileName
        );

        Assert.True(File.Exists(savedFilePath));

        var savedFileInfo = new FileInfo(savedFilePath);

        Assert.Equal(maxFileSize, savedFileInfo.Length);

        _reviewRepositoryMock.Verify( r => r.AddReviewAsync(It.IsAny<Review>()), Times.Once);

        Directory.Delete(_testDirectory, true);
    }

    //Негативний тест - фотографія, розмір якої перевищує встановлене обмеження, відхиляється.
    [Fact]
    public async Task CreateAsync_PhotoExceedsMaximumSize_ReturnsError()
    {
        // Arrange
        var plant = new Plant { Id = 1 };

        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!"
        };

        var photo = new Mock<IFormFile>();

        photo.Setup(p => p.Length).Returns(5 * 1024 * 1024 + 1);

        model.Photo = photo.Object;

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        // Act
        var result = await _reviewService.CreateAsync(1, "user123", model);

        // Assert
        Assert.Equal("Розмір фотографії не повинен перевищувати 5 МБ.", result);

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()), Times.Never);
    }

    // Негативний тест - фотографія недопустимого формату відхиляється.
    [Fact]
    public async Task CreateAsync_InvalidContentType_ReturnsError()
    {
        // Arrange
        var plant = new Plant
        {
            Id = 1,
            Name = "Hydrangea Annabelle"
        };

        _reviewRepositoryMock.Setup(r => r.GetPlantByIdAsync(1)).ReturnsAsync(plant);

        var photoContent = new byte[] { 1, 2, 3 };

        using var stream = new MemoryStream(photoContent);

        var photo = new FormFile(
            stream,
            0,
            photoContent.Length,
            "Photo",
            "flower.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/plain"
        };

        var model = new ReviewViewModel
        {
            Rating = 5,
            Comment = "Чудова рослина!",
            Photo = photo
        };

        // Act
        var result = await _reviewService.CreateAsync( 1, "user123", model);

        // Assert
        Assert.Equal("Завантажений файл не є допустимим зображенням.", result);

        _reviewRepositoryMock.Verify(r => r.GetPlantByIdAsync(1), Times.Once);

        _reviewRepositoryMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>()),Times.Never);
    }
}