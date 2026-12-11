using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.ViewModels;

public class ReviewViewModel
{
    [Required(ErrorMessage = "Поставте оцінку.")]
    [Range(1, 5, ErrorMessage = "Оцінка має бути від 1 до 5.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Напишіть текст відгуку.")]
    [StringLength(1000, MinimumLength = 5,
        ErrorMessage = "Відгук має містити від 5 до 1000 символів.")]
    public string Comment { get; set; } = string.Empty;

    public IFormFile? Photo { get; set; }
}
