using Microsoft.Data.SqlClient;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using SkynetMovies.Data;
using SkynetMovies.Services;

namespace SkynetMovies.Models
{
    public static class SeedData
    {

        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new SkynetMoviesContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<SkynetMoviesContext>>()))
            {
                if (context == null || context.Movie == null)
                {
                    throw new ArgumentNullException(nameof(context));
                }

                // Look for any movies
                if (context.Movie.Any())
                {
                    return;
                }


                DbServices dbs = new DbServices();
                var movies = dbs.GetMovies();

                foreach (var movie in movies)
                {
                    context.Movie.Add(movie);
                }
                context.SaveChanges();
            }
        }
    }
}
