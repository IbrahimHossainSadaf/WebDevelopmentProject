using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.CompanyTreasury
{
    public class DeleteModel : PageModel
    {
        private readonly WebDevelopmentProject.Data.WebDevelopmentProjectContext _context;

        public DeleteModel(WebDevelopmentProject.Data.WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Treasury Treasury { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var treasury = await _context.Treasury.FirstOrDefaultAsync(m => m.Id == id);

            if (treasury == null)
            {
                return NotFound();
            }
            else
            {
                Treasury = treasury;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var treasury = await _context.Treasury.FindAsync(id);
            if (treasury != null)
            {
                Treasury = treasury;
                _context.Treasury.Remove(Treasury);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
