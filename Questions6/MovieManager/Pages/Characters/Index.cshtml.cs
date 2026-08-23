using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Characters
{
    public class IndexModel : PageModel
    {
        private readonly MovieContext _context;

        public IndexModel(MovieContext context)
        {
            _context = context;
        }

        public IList<Character> Characters { get; set; } = new List<Character>();

        public async Task OnGetAsync()
        {
            Characters = await _context.Characters
                .Include(c => c.Movie)
                .Include(c => c.Actor)
                .ToListAsync();
        }
    }
}