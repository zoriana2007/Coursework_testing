using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.ViewModels;

namespace HydrangeaGarden.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IWebHostEnvironment _environment;

    public ReviewService(IReviewRepository reviewRepository,IWebHostEnvironment environment)
    {
        _reviewRepository = reviewRepository;
        _environment = environment;
    }

    public async Task<string?> CreateAsync(int plantId, string userId, ReviewViewModel model)
    {
        var plant = await _reviewRepository.GetPlantByIdAsync(plantId);

        if (plant == null)
        {
            return "Товар не знайдено.";
        }

        string? imageUrl = null;

        if (model.Photo != null && model.Photo.Length > 0)
        {
            const long maxFileSize = 5 * 1024 * 1024;

            if (model.Photo.Length > maxFileSize)
            {
                return "Розмір фотографії не повинен перевищувати 5 МБ.";
            }

            var extension = Path.GetExtension(model.Photo.FileName)
                .ToLowerInvariant();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                return "Дозволені формати фотографій: JPG, JPEG, PNG, WEBP.";
            }

            var allowedContentTypes = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!allowedContentTypes.Contains(model.Photo.ContentType))
            {
                return "Завантажений файл не є допустимим зображенням.";
            }

            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "reviews"
            );

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.Photo.CopyToAsync(stream);
            }

            imageUrl = $"/images/reviews/{fileName}";
        }

        var review = new Review
        {
            PlantId = plantId,
            UserId = userId,
            Rating = model.Rating,
            Comment = model.Comment,
            ImageUrl = imageUrl,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddReviewAsync(review);

        return null;
    }
}
