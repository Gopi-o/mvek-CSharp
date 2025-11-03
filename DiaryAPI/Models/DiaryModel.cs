using System.ComponentModel.DataAnnotations;

namespace DiaryAPI.Models;

public class DiaryModel
{
    private static int _nextId = 1;
    public int Id { get; set; } =  ++_nextId;
    
    [Required(ErrorMessage = "Введите наавание")]
    [MaxLength(128)]
    public string Title { get; set; } = "";
    
    [Required(ErrorMessage = "Введите краткое описаие")]
    [MaxLength(256)]
    public string Description { get; set; } = "";
    
    [StringLength(2000, MinimumLength = 128, ErrorMessage = "Полное описание не может быть короче краткого!")]
    public string Content { get; set; } = "";
    
    [Required(ErrorMessage = "Введите автора")]
    public string Author { get; set; } = "";
    
    public DateTime CreateTime { get; set; } = DateTime.Now;
    
    public string DisplayTitle => string.IsNullOrEmpty(Title) ? CreateTime.ToString("yy-MM-dd") : Title;
}

