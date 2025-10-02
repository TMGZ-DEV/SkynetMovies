using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkynetMovies.Data;
using SkynetMovies.Models;

namespace SkynetMovies.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        private readonly SkynetMovies.Data.SkynetMoviesContext _context;

        public DetailsModel(SkynetMovies.Data.SkynetMoviesContext context)
        {
            _context = context;
        }

        public Movie Movie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.ID == id);

            if (movie is not null)
            {
                Movie = movie;

                return Page();
            }

            return NotFound();
        }
    }
}
