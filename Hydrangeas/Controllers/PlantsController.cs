using HydrangeaGarden.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HydrangeaGarden.Controllers;

public class PlantsController : Controller
{
    private readonly IPlantRepository _plantRepository;

    public PlantsController(IPlantRepository plantRepository)
    {
        _plantRepository = plantRepository;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? sortOrder)
    {
        var plants = await _plantRepository.GetPlantsAsync(search, categoryId, sortOrder);

        var categories = await _plantRepository.GetCategoriesAsync();

        ViewBag.Categories = categories;
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.SortOrder = sortOrder;

        return View(plants);
    }

    public async Task<IActionResult> Details(int? id, string? returnUrl)
    {
        if (id == null)
        {
            return NotFound();
        }

        var plant = await _plantRepository.GetPlantByIdAsync(id.Value);

        if (plant == null)
        {
            return NotFound();
        }

        ViewBag.Reviews = await _plantRepository.GetPlantReviewsAsync(id.Value);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            ViewBag.ReturnUrl = returnUrl;
        }
        else
        {
            ViewBag.ReturnUrl = Url.Action("Index", "Plants");
        }

        return View(plant);
    }
}
