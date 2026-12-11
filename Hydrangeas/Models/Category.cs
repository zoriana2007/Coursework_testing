using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.Models;
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву категорії")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
    public List<Plant> Plants { get; set; } = new();
}
