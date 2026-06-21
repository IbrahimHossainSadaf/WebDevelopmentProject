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
    public class IndexModel : PageModel
    {
        private readonly WebDevelopmentProject.Data.WebDevelopmentProjectContext _context;

        public IndexModel(WebDevelopmentProject.Data.WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        public IList<WithdrawalRequest> WithdrawalRequest { get;set; } = default!;

        public async Task OnGetAsync()
        {
            WithdrawalRequest = await _context.WithdrawalRequest.ToListAsync();
        }
    }
}
