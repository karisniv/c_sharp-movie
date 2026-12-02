using Microsoft.AspNetCore.Mvc;
using MovieWebAPI.DTO;
using MovieWebAPI.Models;
using MovieWebAPI.Services;

namespace MovieWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService movieService;
        private readonly ILogger<MovieController> logger;

        public MovieController(
            IMovieService _movieService,
            ILogger<MovieController> _logger)
        {
            movieService = _movieService;
            logger = _logger;
        }

        // GET: api/Movie/GetAllMovies
        [HttpGet("GetAllMovies")]
        public async Task<ActionResult<IEnumerable<MovieResponseDTO>>> GetAllMovies()
        {
            logger.LogInformation("GetAllMovies endpoint called");

            var allMovies = await movieService.GetAll();

            var movieDTOs = allMovies.Select(movie => new MovieResponseDTO
            {
                Id = movie.Id,
                Name = movie.Name,
                Description = movie.Description,
                Type = movie.Type,
                Rating = movie.Rating
            });

            logger.LogInformation("Movies retrieved successfully");

            return Ok(movieDTOs);
        }

        // GET: api/Movie/GetMoviesAboveRating/7
        [HttpGet("GetMoviesAboveRating/{rating:int}")]
        public async Task<ActionResult<IEnumerable<MovieResponseDTO>>> GetMoviesAboveRating(
            int rating)
        {
            logger.LogInformation(
                "Retrieving movies with rating above {Rating}", rating);

            var highRatedMovies =
                await movieService.GetMoviesAboveRating(rating);

            var movieDTOs = highRatedMovies.Select(movie => new MovieResponseDTO
            {
                Id = movie.Id,
                Name = movie.Name,
                Description = movie.Description,
                Type = movie.Type,
                Rating = movie.Rating
            });

            logger.LogInformation(
                "Retrieved {MovieCount} high-rated movies",
                movieDTOs.Count());

            return Ok(movieDTOs);
        }

        // POST: api/Movie/CreateMovie
        [HttpPost("CreateMovie")]
        public async Task<ActionResult<string>> CreateMovie(
            [FromBody] MovieResponseDTO movieDTO)
        {
            logger.LogInformation(
                "Creating movie: {MovieName}", movieDTO.Name);

            var newMovie = new MovieProp
            {
                Name = movieDTO.Name,
                Description = movieDTO.Description,
                Type = movieDTO.Type,
                Rating = movieDTO.Rating
            };

            var created = await movieService.CreateMovieAsync(newMovie);

            if (!created)
            {
                logger.LogWarning(
                    "Movie {MovieName} was not created", movieDTO.Name);

                return BadRequest("Movie not created");
            }

            logger.LogInformation(
                "Movie {MovieName} created successfully", movieDTO.Name);

            return Ok("Movie created successfully");
        }

        // DELETE: api/Movie/DeleteMovie/1
        [HttpDelete("DeleteMovie/{id:int}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            logger.LogInformation(
                "Deleting movie with ID: {MovieId}", id);

            var deleted = await movieService.DeleteMovieAsync(id);

            if (!deleted)
            {
                logger.LogWarning(
                    "Movie with ID {MovieId} not found", id);

                return NotFound("Movie not found");
            }

            logger.LogInformation(
                "Movie with ID {MovieId} deleted successfully", id);

            return NoContent();
        }
    }
}
