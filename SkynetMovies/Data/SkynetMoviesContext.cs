using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkynetMovies.Models;

namespace SkynetMovies.Data
{
    public class SkynetMoviesContext : DbContext
    {
        public SkynetMoviesContext (DbContextOptions<SkynetMoviesContext> options)
            : base(options)
        {
        }

        public DbSet<SkynetMovies.Models.Movie> Movie { get; set; } = default!;
    }
}
