using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.ManagePositions
{
    [Authorize(Policy = "RequireAdminRole")]
    public class EditModel : PageModel
    {
        private readonly WebDevelopmentProjectContext _context;

        public EditModel(WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Position Position { get; set; } = new Position();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                // create new
                return Page();
            }

            var pos = await _context.Position.FirstOrDefaultAsync(p => p.Id == id);
            if (pos == null) return NotFound();

            Position = pos;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            if (Position.Id == 0)
            {
                _context.Position.Add(Position);
            }
            else
            {
                _context.Attach(Position).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
