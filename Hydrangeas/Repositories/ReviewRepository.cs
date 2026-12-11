using HydrangeaGarden.Data;
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HydrangeaGarden.Repositories;
public class ReviewRepository : IReviewRepository
{
    private readonly ApplicationDbContext _context;

    public ReviewRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Plant?> GetPlantByIdAsync(int plantId)
    {
        return await _context.Plants.FirstOrDefaultAsync(p => p.Id == plantId);
    }

    public async Task AddReviewAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }
}
