
using Microsoft.EntityFrameworkCore;
using MovieWebAPI.Data;
using MovieWebAPI.Models;

namespace MovieWebAPI.Services
{
    public class MovieService : IMovieService
    {
        private readonly MovieDbContext movieDbContext;

        public MovieService(MovieDbContext _movieDbContext)
        {
            movieDbContext = _movieDbContext;
        }

        public async Task<IEnumerable<MovieProp>> GetAll()
        {
            var allMovies = await movieDbContext.MovieProps.ToListAsync();
            return allMovies;
        }

        public async Task<IEnumerable<MovieProp>> GetMoviesAboveRating(int rating)
        {
            var highRatedMovies = await movieDbContext.MovieProps
                .Where(x => x.Rating > rating)
                .ToListAsync();

            return highRatedMovies;
        }

        public async Task<bool> CreateMovieAsync(MovieProp newMovie)
        {
            await movieDbContext.MovieProps.AddAsync(newMovie);
            await movieDbContext.SaveChangesAsync();

            return true;
        }

        // DELETE: Delete a movie using its ID
        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await movieDbContext.MovieProps.FindAsync(id);

            if (movie == null)
            {
                return false;
            }

            movieDbContext.MovieProps.Remove(movie);
            await movieDbContext.SaveChangesAsync();

            return true;
        }
    }
}
