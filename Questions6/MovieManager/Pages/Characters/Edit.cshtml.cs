using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Characters
{
    public class EditModel : PageModel
    {
        private readonly MovieContext _context;

        public EditModel(MovieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Character Character { get; set; } = default!;

        public SelectList MovieList { get; set; } = default!;
        public SelectList ActorList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int movieId, int actorId)
        {
            Character = await _context.Characters
                .FirstOrDefaultAsync(c => c.MovieId == movieId && c.ActorId == actorId);

            if (Character == null)
                return NotFound();

            MovieList = new SelectList(await _context.Movies.ToListAsync(), "Id", "Title", Character.MovieId);
            ActorList = new SelectList(await _context.Actors.ToListAsync(), "Id", "Name", Character.ActorId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Update(Character);

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}