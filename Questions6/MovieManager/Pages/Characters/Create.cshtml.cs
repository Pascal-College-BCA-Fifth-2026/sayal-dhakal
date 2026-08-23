using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieManager.Data;
using MovieManager.Models;

namespace MovieManager.Pages.Characters
{
    public class CreateModel : PageModel
    {
        private readonly MovieContext _context;

        public CreateModel(MovieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Character Character { get; set; } = new();

        public SelectList MovieList { get; set; } = default!;
        public SelectList ActorList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            MovieList = new SelectList(await _context.Movies.ToListAsync(), "Id", "Title");
            ActorList = new SelectList(await _context.Actors.ToListAsync(), "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                MovieList = new SelectList(await _context.Movies.ToListAsync(), "Id", "Title");
                ActorList = new SelectList(await _context.Actors.ToListAsync(), "Id", "Name");
                return Page();
            }

            _context.Characters.Add(Character);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}