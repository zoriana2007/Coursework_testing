using System.ComponentModel.DataAnnotations;

namespace HydrangeaGarden.ViewModels;
public class RegisterViewModel
{
    [Required(ErrorMessage = "Введіть ім'я та прізвище")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту")]
    [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль")]
    [StringLength(100, MinimumLength = 6,
        ErrorMessage = "Пароль повинен містити щонайменше 6 символів")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Підтвердіть пароль")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не збігаються")]
    public string ConfirmPassword { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}