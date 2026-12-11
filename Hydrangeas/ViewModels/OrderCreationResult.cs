namespace HydrangeaGarden.ViewModels;
public class OrderCreationResult
{
    public int? OrderId { get; set; }
    public string? Error { get; set; }
    public bool Success => OrderId.HasValue;
}