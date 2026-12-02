
using MovieWebAPI.Models;

namespace MovieWebAPI.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieProp>> GetAll();

        Task<IEnumerable<MovieProp>> GetMoviesAboveRating(int rating);

        Task<bool> CreateMovieAsync(MovieProp newMovie);

        Task<bool> DeleteMovieAsync(int id);
    }
}
