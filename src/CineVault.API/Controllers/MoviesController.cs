using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CineVault.API.Controllers;

// Основа ЛР10. Маршрути v1 з ЛР8. Єгор Садковий.
[ApiVersion(1.0, Deprecated = true)]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[Route("api/[controller]/[action]")]
public sealed class MoviesController : ControllerBase
{
    private readonly IMovieRepository movieRepository;

    // ЛР9, завдання 1. Базове логування каталогу фільмів. Єгор Садковий.
    private readonly ILogger<MoviesController> logger;

    public MoviesController(
        IMovieRepository movieRepository,
        ILogger<MoviesController> logger)
    {
        this.movieRepository = movieRepository;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieResponse>>> GetMovies()
    {
        this.logger.LogInformation("Movie catalog requested.");

        var movies = await this.movieRepository.GetAll();

        var response = movies.Select(MovieResponse.FromEntity);

        return base.Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieResponse>> GetMovieById(int id)
    {
        // ЛР9, завдання 3. Ідентифікатор запитаного фільму. Єгор Садковий.
        this.logger.LogInformation("Movie {MovieId} requested.", id);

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
        this.logger.LogInformation("Movie {MovieId} created.", movie.Id);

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