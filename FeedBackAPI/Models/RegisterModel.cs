using System.ComponentModel.DataAnnotations;

namespace FeedBackAPI.Models;

public class RegisterModel
{
    [Required(ErrorMessage = "Введите логин")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов")]
    public string Login { get; set; } = "";
    
    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Минимум 6 символов")]
    public string Password { get; set; } = "";
    
    [Required]
    [EmailAddress(ErrorMessage = "Некорректный Email")]
    public string Email { get; set; } = "";
}