using Microsoft.AspNetCore.Mvc;
using MovieCatalogAPI.Models;

namespace MovieCatalogAPI.Controllers;

[ApiController]
[Route("api/Movies")]
public class MoviesController : ControllerBase
{
    private static readonly Dictionary<string, Movie> Movies = new();
    
    [HttpGet]
    public IActionResult GetAllMovies()
    {
        return Ok(Movies.Values.Select(c => new { id = c.Id, display = c.GetDisplay() }));
    }

    [HttpGet("{id}")]
    public IActionResult GetMovieById(string id)
    {
        if (Movies.TryGetValue(id, out var movie))
            return Ok(new { movie.Id, movie.Title, movie.Director, display = movie.GetDisplay() });
        return NotFound();
    }

    [HttpGet("directors/{director}")]
    public IActionResult GetMovieByDirector(string director)
    {
        var movies = Movies.Values.Where(m => m.Director == director).ToList();
    
        if (movies.Count == 0)
            return NotFound();
    
        return Ok(movies.Select(m => new { m.Id, m.Title, m.Director }));
    }

    [HttpPost]
    public IActionResult CreateMovie([FromBody] MovieCreateDto request)
    {

        Movie movie = int.Parse(request.Duration) > 0 ? new Movie { Title = request.Title, Genre = request.Genre, Duration = request.Duration, Director = request.Director } : null;
        Movies[movie.Id] = movie;
        return Ok(new { id = movie.Id, display = movie.GetDisplay() });
    }
    
    [HttpPut("{id}")]
    public IActionResult DeleteMovie(string id)
    {
        if(Movies.Remove(id))
            return Ok("Deleted");
        return NotFound();
    }
}