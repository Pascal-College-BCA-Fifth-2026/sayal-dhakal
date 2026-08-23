using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly MovieContext _context;

        public IndexModel(MovieContext context)
        {
            _context = context;
        }

        public List<Movie> FlopMovies { get; set; } = new();

        public List<Character> HighestPaidActors { get; set; } = new();

        public async Task OnGetAsync()
        {
            FlopMovies = await _context.Movies
                .OrderBy(m => m.Gross - m.Budget)
                .Take(10)
                .ToListAsync();

            HighestPaidActors = await _context.Characters
                .Include(c => c.Actor)
                .OrderByDescending(c => c.Pay)
                .Take(5)
                .ToListAsync();
        }
    }
}