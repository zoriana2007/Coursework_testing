using HydrangeaGarden.Services;
using HydrangeaGarden.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HydrangeaGarden.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly ReviewService _reviewService;

    public ReviewsController(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create( int plantId, ReviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ReviewError"] = "Перевірте правильність заповнення форми відгуку.";
            return RedirectToAction("Details","Plants",new { id = plantId });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var error = await _reviewService.CreateAsync(
            plantId,
            userId,
            model
        );

        if (error != null)
        {
            TempData["ReviewError"] = error;
        }
        else
        {
            TempData["ReviewSuccess"] = "Ваш відгук успішно додано!";
        }

        return RedirectToAction(
            "Details",
            "Plants",
            new { id = plantId }
        );
    }
}
