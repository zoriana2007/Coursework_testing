using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.ViewModels;
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Введіть ім'я та прізвище")]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть номер телефону")]
    [Phone(ErrorMessage = "Введіть коректний номер телефону")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть адресу доставки")]
    [StringLength(300)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Email|Phone|None)$",ErrorMessage = "Оберіть допустимий спосіб зв'язку.")]
    public string ContactPreference { get; set; } = "Email";
}