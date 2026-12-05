using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CineVault.Presentation.Controllers;

// ЛР8, завдання 6 і 7. Окремий контролер Movies для v2
[ApiVersion(2.0)]
[ControllerName("Movies")]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public sealed class MoviesV2Controller : ControllerBase
{
    private readonly IMovieRepository movieRepository;

    public MoviesV2Controller(IMovieRepository movieRepository)
    {
        this.movieRepository = movieRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieResponse>>> GetMovies()
    {
        var movies = await this.movieRepository.GetAll();

        var response = movies.Select(MovieResponse.FromEntity);

        return base.Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieResponse>> GetMovieById(int id)
    {
        var movie = await this.movieRepository.GetById(id);

        if (movie is null)
        {
            return base.NotFound();
        }

        return base.Ok(MovieResponse.FromEntity(movie));
    }

    [HttpPost]
    public async Task<ActionResult> CreateMovie(MovieRequest request)
    {
        var movie = request.ToEntity();

        await this.movieRepository.Create(movie);

        return base.Created();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateMovie(int id, MovieRequest request)
    {
        var movie = await this.movieRepository.GetById(id);

        if (movie is null)
        {
            return base.NotFound();
        }

        request.ApplyTo(movie);

        await this.movieRepository.Update(movie);

        return base.Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMovie(int id)
    {
        var movie = await movieRepository.GetById(id);

        if (movie is null)
        {
            return base.NotFound();
        }

        await this.movieRepository.Delete(movie);

        return base.NoContent();
    }
}