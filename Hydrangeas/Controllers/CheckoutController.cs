using System.Text.Json;
using HydrangeaGarden.Models;
using HydrangeaGarden.Services;
using HydrangeaGarden.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace HydrangeaGarden.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private const string CartSessionKey = "Cart";

    private readonly OrderService _orderService;

    public CheckoutController(OrderService orderService)
    {
        _orderService = orderService;
    }

    private List<CartItem> GetCartItems()
    {
        var cartJson = HttpContext.Session.GetString(CartSessionKey);

        if (string.IsNullOrEmpty(cartJson))
        {
            return new List<CartItem>();
        }

        return JsonSerializer.Deserialize<List<CartItem>>(cartJson)?? new List<CartItem>();
    }

    [HttpGet]
    public IActionResult Index()
    {
        var cartItems = GetCartItems();

        if (cartItems.Count == 0)
        {
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cartItems = GetCartItems();

        if (cartItems.Count == 0)
        {
            return RedirectToAction("Index", "Cart");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Challenge();
        }

        var result = await _orderService.CreateOrderAsync(
            cartItems,
            model,
            userId
        );

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "Не вдалося оформити замовлення."
            );

            return View(model);
        }

        HttpContext.Session.Remove(CartSessionKey);

        return RedirectToAction(
            nameof(Success),
            new { id = result.OrderId }
        );
    }

    [HttpGet]
    public async Task<IActionResult> Success(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Challenge();
        }

        var order = await _orderService.GetOrderByIdAsync(id, userId);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}