namespace HydrangeaGarden.ViewModels;
public class CartViewModel
{
    public List<CartProductViewModel> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
}

public class CartProductViewModel
{
    public int PlantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal TotalPrice => Price * Quantity;
}