using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.PayrollRequests
{
    public class DeleteModel : PageModel
    {
        private readonly WebDevelopmentProject.Data.WebDevelopmentProjectContext _context;

        public DeleteModel(WebDevelopmentProject.Data.WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WithdrawalRequest WithdrawalRequest { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var withdrawalrequest = await _context.WithdrawalRequest.FirstOrDefaultAsync(m => m.Id == id);

            if (withdrawalrequest == null)
            {
                return NotFound();
            }
            else
            {
                WithdrawalRequest = withdrawalrequest;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var withdrawalrequest = await _context.WithdrawalRequest.FindAsync(id);
            if (withdrawalrequest != null)
            {
                WithdrawalRequest = withdrawalrequest;
                _context.WithdrawalRequest.Remove(WithdrawalRequest);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
