namespace MovieCatalogAPI.Models;

public class MovieCreateDto
{
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Duration { get; set; } = "";
    public string Director { get; set; } = "";
}