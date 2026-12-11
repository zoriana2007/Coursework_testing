using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.Models;
public class Review
{
    public int Id { get; set; }

    [Required]
    public int PlantId { get; set; }
    public Plant? Plant { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
