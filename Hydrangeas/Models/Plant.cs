using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.Models;
public class Plant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву сорту")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть опис")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 10000)]
    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    [Range(1, 1000)]
    public int? Height { get; set; }

    public string? FloweringPeriod { get; set; }
    public string? Hardiness { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
