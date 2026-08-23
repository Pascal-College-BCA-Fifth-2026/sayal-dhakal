using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Actors
{
    public class IndexModel : PageModel
    {
        private readonly MovieContext _context;

        public IndexModel(MovieContext context)
        {
            _context = context;
        }

        public IList<Actor> Actors { get; set; } = new List<Actor>();

        public async Task OnGetAsync()
        {
            Actors = await _context.Actors.ToListAsync();
        }
    }
}