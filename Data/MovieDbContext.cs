using Microsoft.EntityFrameworkCore;
using MovieWebAPI.Models;

namespace MovieWebAPI.Data
{
    public class MovieDbContext: DbContext
    {
        public DbSet<MovieProp> MovieProps { get; set; }
        public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
            {
        }
    }
}
