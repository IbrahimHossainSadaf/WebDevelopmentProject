using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.ManagePositions
{
    [Authorize(Policy = "RequireAdminRole")]
    public class IndexModel : PageModel
    {
        private readonly WebDevelopmentProjectContext _context;

        public IndexModel(WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        public IList<Position> Positions { get; set; } = new List<Position>();

        public async Task OnGetAsync()
        {
            Positions = await _context.Position.OrderBy(p => p.Title).ToListAsync();
        }
    }
}
