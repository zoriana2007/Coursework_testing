using System.Text.Json;
using HydrangeaGarden.Models;
using HydrangeaGarden.Services;
using Microsoft.AspNetCore.Mvc;

namespace HydrangeaGarden.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "Cart";

    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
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

    private void SaveCartItems(List<CartItem> cartItems)
    {
        var cartJson = JsonSerializer.Serialize(cartItems);

        HttpContext.Session.SetString(CartSessionKey, cartJson);
    }

    public async Task<IActionResult> Index()
    {
        var cartItems = GetCartItems();

        var cart = await _cartService.GetCartAsync(cartItems);

        SaveCartItems(
            cart.Items.Select(item => new CartItem
            {
                PlantId = item.PlantId,
                Quantity = item.Quantity
            }).ToList()
        );

        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int plantId, int quantity = 1)
    {
        var cartItems = GetCartItems();

        bool result = await _cartService.AddToCartAsync(
            cartItems,
            plantId,
            quantity
        );

        if (!result)
        {
            TempData["CartError"] = "Не вдалося додати товар. Перевірте його наявність та кількість.";
            return RedirectToAction("Index", "Plants");
        }

        SaveCartItems(cartItems);

        TempData["CartSuccess"] = "Товар додано до кошика!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int plantId, int quantity)
    {
        var cartItems = GetCartItems();

        bool result = await _cartService.UpdateQuantityAsync(
            cartItems,
            plantId,
            quantity
        );

        if (!result)
        {
            TempData["CartError"] = "Не вдалося змінити кількість товару.";
            return RedirectToAction(nameof(Index));
        }

        SaveCartItems(cartItems);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int plantId)
    {
        var cartItems = GetCartItems();

        _cartService.RemoveFromCart(cartItems, plantId);

        SaveCartItems(cartItems);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CartSessionKey);
        return RedirectToAction(nameof(Index));
    }
}