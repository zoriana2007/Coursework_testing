using HydrangeaGarden.Data;
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HydrangeaGarden.Repositories;
public class PlantRepository : IPlantRepository
{
    private readonly ApplicationDbContext _context;

    public PlantRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Plant>> GetPlantsAsync(string? search, int? categoryId, string? sortOrder)
    {
        var plants = _context.Plants.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            plants = plants.Where(p => p.Name.Contains(search));
        }

        if (categoryId.HasValue)
        {
            plants = plants.Where(p => p.CategoryId == categoryId.Value);
        }

        plants = sortOrder switch
        {
            "price_asc" => plants.OrderBy(p => p.Price),
            "price_desc" => plants.OrderByDescending(p => p.Price),
            "name" => plants.OrderBy(p => p.Name),
            _ => plants.OrderBy(p => p.Id)
        };

        return await plants.ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Plant?> GetPlantByIdAsync(int id)
    {
        return await _context.Plants.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Review>> GetPlantReviewsAsync(int plantId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.PlantId == plantId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Plant>> GetPopularPlantsAsync()
    {
        return await _context.Plants
            .Include(p => p.Category)
            .Where(p => p.StockQuantity > 0)
            .OrderBy(p => p.Id)
            .Take(3)
            .ToListAsync();
    }
}
