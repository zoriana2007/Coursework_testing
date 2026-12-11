using HydrangeaGarden.Models;

namespace HydrangeaGarden.Repositories.Interfaces;
public interface IReviewRepository
{
    Task<Plant?> GetPlantByIdAsync(int plantId);
    Task AddReviewAsync(Review review);
}
