using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HydrangeaGarden.Controllers;

public class HomeController : Controller
{
    private readonly IPlantRepository _plantRepository;

    public HomeController(IPlantRepository plantRepository)
    {
        _plantRepository = plantRepository;
    }

    public async Task<IActionResult> Index()
    {
        var popularPlants = await _plantRepository.GetPopularPlantsAsync();
        var categories = await _plantRepository.GetCategoriesAsync();

        ViewBag.Categories = categories;

        return View(popularPlants);
    }
}
