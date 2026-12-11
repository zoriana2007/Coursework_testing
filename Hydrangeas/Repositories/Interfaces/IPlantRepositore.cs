using HydrangeaGarden.Models;

namespace HydrangeaGarden.Repositories.Interfaces;
public interface IPlantRepository
{
    Task<List<Plant>> GetPlantsAsync(string? search, int? categoryId, string? sortOrder);

    Task<List<Category>> GetCategoriesAsync();
    Task<Plant?> GetPlantByIdAsync(int id);
    Task<List<Review>> GetPlantReviewsAsync(int plantId);
    Task<List<Plant>> GetPopularPlantsAsync();
}
