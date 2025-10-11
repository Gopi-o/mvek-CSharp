namespace MovieCatalogAPI.Models;

public abstract class Catalog
{
    private static int _nextId = 1;
    public string Id { get; set; } = (_nextId++).ToString();
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Duration { get; set; } = "";
    public string Director { get; set; } = "";

    public abstract string GetDisplay();
}


public class Movie :  Catalog
{
    public override string GetDisplay()
    {
        //return $"Личный контракт:  {Tell} - {Fullname}";
        return $"Фильм {Title} имеет жанр {Genre}. Длительность фильма {Duration} час. " +
               $"Выпустлся режисером {Director}";
    }
}