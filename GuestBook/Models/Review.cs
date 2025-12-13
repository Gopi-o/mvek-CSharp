using System.ComponentModel.DataAnnotations;

namespace GuestBook.Models;

public class Review
{
    public int id { get; set; }
    
    [Required(ErrorMessage = "Поле `Автор` является обязательным!")]
    [Display(Name = "Автор")]
    public string Author { get; set; } = String.Empty;
    
    [Required(ErrorMessage = "Поле `Текст` является обязательным!")]
    [Display(Name = "Текст отзыва")]
    [DataType(DataType.MultilineText)]
    public string Text { get; set; } = String.Empty;
    
    [Display(Name = "Дата создания ")]
    [DataType(DataType.DateTime)]
    public DateTime Created_At {get; set;}
}