using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.Models;
public class Order
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string DeliveryAddress { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Нове";
    public List<OrderItem> OrderItems { get; set; } = new();
    public string ContactPreference { get; set; } = "Електронна пошта";
    public string? UserId { get; set; }
}