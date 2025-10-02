using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkynetMovies.Data;
using SkynetMovies.Models;

namespace SkynetMovies.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly SkynetMovies.Data.SkynetMoviesContext _context;

        public IndexModel(SkynetMovies.Data.SkynetMoviesContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get;set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public SelectList? Notes { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? MovieNote { get; set; }

        public int PageSize { get; set; } = 20;
        public int PageNumber { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        
        public bool HasPreviousPage
        {
            get { return PageNumber > 1; }
        }
        public bool HasNextPage
        {
            get { return PageNumber < TotalPages; }
        }

        public async Task OnGetAsync(int pageNumber = 1, string sortOrder = "name_asc")
        {

            ViewData["NameSort"] = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewData["TimeSort"] = sortOrder == "time_asc" ? "time_desc" : "time_asc";
            ViewData["NoteSort"] = sortOrder == "note_asc" ? "note_desc" : "note_asc";


            var movies = from m in _context.Movie
                         select m;

            if (!string.IsNullOrEmpty(SearchString))
            {
                movies = movies.Where(s => s.Name.Contains(SearchString));
            }

            if (!string.IsNullOrEmpty(MovieNote))
            {
                movies = movies.Where(x => x.Note == MovieNote);
            }

            switch (sortOrder)
            {
                case "name_asc":
                    movies = movies.OrderBy(x => x.Name);
                    break;
                case "name_desc":
                    movies = movies.OrderByDescending(x => x.Name);
                    break;
                case "time_asc":
                    movies = movies.OrderBy(x => x.Time);
                    break;
                case "time_desc":
                    movies = movies.OrderByDescending(x => x.Time);
                    break;
                case "note_asc":
                    movies = movies.OrderBy(x => x.Note);
                    break;
                case "note_desc":
                    movies = movies.OrderByDescending(x => x.Note);
                    break;
                default:
                    movies = movies.OrderBy(x => x.Name);
                    break;
            }

            TotalPages = (int)Math.Ceiling(movies.Count() / (double)PageSize);
            PageNumber = pageNumber;
            movies = movies.Skip((PageNumber - 1) * PageSize).Take(PageSize);


            Movie = await movies.ToListAsync();
        }
    }
}
