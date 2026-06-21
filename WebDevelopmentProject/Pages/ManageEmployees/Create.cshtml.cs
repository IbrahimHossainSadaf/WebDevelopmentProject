using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.ManageEmployees
{
    public class CreateModel : PageModel
    {
        private readonly WebDevelopmentProject.Data.WebDevelopmentProjectContext _context;

        public CreateModel(WebDevelopmentProject.Data.WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        public IList<WebDevelopmentProject.Models.Position> Positions { get; set; } = new List<WebDevelopmentProject.Models.Position>();

        public async Task OnGetAsync()
        {
            Positions = await _context.Position.OrderBy(p => p.Title).ToListAsync();
        }

        [BindProperty]
        public Employee Employee { get; set; } = default!;

        [BindProperty]
        public int SelectedPositionId { get; set; }

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Positions = await _context.Position.OrderBy(p => p.Title).ToListAsync();
                return Page();
            }

            if (SelectedPositionId > 0)
            {
                var pos = await _context.Position.FindAsync(SelectedPositionId);
                if (pos != null)
                {
                    Employee.Position = pos.Title;
                    Employee.BaseSalary = pos.Salary;
                }
            }

            _context.Employee.Add(Employee);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
