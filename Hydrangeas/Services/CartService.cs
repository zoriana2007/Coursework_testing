using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.ViewModels;

namespace HydrangeaGarden.Services;

public class CartService
{
    private readonly IPlantRepository _plantRepository;

    public CartService(IPlantRepository plantRepository)
    {
        _plantRepository = plantRepository;
    }

    public async Task<CartViewModel> GetCartAsync(List<CartItem> cartItems)
    {
        var cart = new CartViewModel();

        foreach (var item in cartItems)
        {
            var plant = await _plantRepository.GetPlantByIdAsync(item.PlantId);

            if (plant == null)
            {
                continue;
            }

            cart.Items.Add(new CartProductViewModel
            {
                PlantId = plant.Id,
                Name = plant.Name,
                ImageUrl = plant.ImageUrl,
                Price = plant.Price,
                Quantity = item.Quantity,
                StockQuantity = plant.StockQuantity
            });
        }

        return cart;
    }

    public async Task<bool> AddToCartAsync( List<CartItem> cartItems, int plantId, int quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }

        var plant = await _plantRepository.GetPlantByIdAsync(plantId);

        if (plant == null || plant.StockQuantity == 0)
        {
            return false;
        }

        var cartItem = cartItems.FirstOrDefault(item => item.PlantId == plantId);

        int currentQuantity = cartItem?.Quantity ?? 0;

        if (currentQuantity + quantity > plant.StockQuantity)
        {
            return false;
        }

        if (cartItem == null)
        {
            cartItems.Add(new CartItem
            {
                PlantId = plantId,
                Quantity = quantity
            });
        }
        else
        {
            cartItem.Quantity += quantity;
        }

        return true;
    }

    public async Task<bool> UpdateQuantityAsync(List<CartItem> cartItems,int plantId, int quantity)
    {
        var cartItem = cartItems.FirstOrDefault(item => item.PlantId == plantId);

        if (cartItem == null)
        {
            return false;
        }

        if (quantity <= 0)
        {
            cartItems.Remove(cartItem);
            return true;
        }

        var plant = await _plantRepository.GetPlantByIdAsync(plantId);

        if (plant == null || quantity > plant.StockQuantity)
        {
            return false;
        }

        cartItem.Quantity = quantity;

        return true;
    }

    public void RemoveFromCart( List<CartItem> cartItems, int plantId)
    {
        var cartItem = cartItems.FirstOrDefault(item => item.PlantId == plantId);

        if (cartItem != null)
        {
            cartItems.Remove(cartItem);
        }
    }
}
