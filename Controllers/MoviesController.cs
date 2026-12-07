using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;
using FinalProject.Data;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public MoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{MovieId}")]
    public IActionResult GetMovie(int MovieId)
    {
        Movies movie = _context.Movies.Find(MovieId);
        if (movie == null)
            return Ok(_context.Movies.ToList());
        return Ok(movie);
    }

    [HttpPost]
    public IActionResult PostMovie(Movies movie)
    {
        _context.Movies.Add(movie);
        _context.SaveChanges();
        return Ok("Movie added successfully");
    }

    [HttpDelete("{MovieId}")]

    public IActionResult DeleteMovies(int MovieId)
    {
        Movies movie = _context.Movies.Find(MovieId);
        if (movie == null)
            return NotFound();
        else
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return Ok("Movie deleted successfully");
        }
    }

    [HttpPut]
    public IActionResult PutStudent(Movies movie)
    {
        try
        {
            _context.Entry(movie).State = EntityState.Modified;
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok("Movie updated successfully");
    }
}
    