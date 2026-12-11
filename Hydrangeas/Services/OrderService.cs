
using HydrangeaGarden.Models;
using HydrangeaGarden.Repositories.Interfaces;
using HydrangeaGarden.ViewModels;

namespace HydrangeaGarden.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPlantRepository _plantRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IPlantRepository plantRepository)
    {
        _orderRepository = orderRepository;
        _plantRepository = plantRepository;
    }

    public async Task<OrderCreationResult> CreateOrderAsync(List<CartItem> cartItems, CheckoutViewModel checkout, string userId)
    {
        if (cartItems.Count == 0)
        {
            return new OrderCreationResult
            {
                Error = "Ваш кошик порожній."
            };
        }

        var orderItems = new List<OrderItem>();
        var plantsToUpdate = new Dictionary<int, (Plant Plant, int Quantity)>();

        decimal totalAmount = 0;

        foreach (var cartItem in cartItems)
        {
            if (cartItem.Quantity <= 0)
            {
                return new OrderCreationResult
                {
                    Error = "Некоректна кількість товару."
                };
            }

            var plant = await _plantRepository.GetPlantByIdAsync(cartItem.PlantId);

            if (plant == null)
            {
                return new OrderCreationResult
                {
                    Error = "Один із товарів більше не доступний."
                };
            }

            int currentQuantity = plantsToUpdate.ContainsKey(plant.Id) ? plantsToUpdate[plant.Id].Quantity : 0;

            int totalQuantity = currentQuantity + cartItem.Quantity;

            if (plant.StockQuantity < totalQuantity)
            {
                return new OrderCreationResult
                {
                    Error = $"Недостатня кількість саджанців сорту {plant.Name}."
                };
            }

            plantsToUpdate[plant.Id] = (plant, totalQuantity);

            orderItems.Add(new OrderItem
            {
                PlantId = plant.Id,
                Quantity = cartItem.Quantity,
                UnitPrice = plant.Price
            });

            totalAmount += plant.Price * cartItem.Quantity;
        }

        foreach (var item in plantsToUpdate.Values)
        {
            item.Plant.StockQuantity -= item.Quantity;
        }

        var order = new Order
        {
            CustomerName = checkout.CustomerName,
            Phone = checkout.Phone,
            Email = checkout.Email,
            DeliveryAddress = checkout.DeliveryAddress,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = "Нове",
            ContactPreference = checkout.ContactPreference,
            OrderItems = orderItems,
            UserId = userId
        };

        await _orderRepository.AddOrderAsync(order);

        return new OrderCreationResult
        {
            OrderId = order.Id
        };
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string userId)
    {
        return await _orderRepository.GetOrderByIdAsync(id, userId);
    }

    public async Task<List<Order>> GetOrdersByUserIdAsync(string userId)
    {
        return await _orderRepository.GetOrdersByUserIdAsync(userId);
    }
}
