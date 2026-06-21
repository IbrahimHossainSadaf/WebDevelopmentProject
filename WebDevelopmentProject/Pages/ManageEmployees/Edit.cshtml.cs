using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.ManageEmployees
{
    public class EditModel : PageModel
    {
        private readonly WebDevelopmentProject.Data.WebDevelopmentProjectContext _context;

        public EditModel(WebDevelopmentProject.Data.WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Employee Employee { get; set; } = default!;

        [BindProperty]
        public int SelectedPositionId { get; set; }

        public IList<WebDevelopmentProject.Models.Position> Positions { get; set; } = new List<WebDevelopmentProject.Models.Position>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee =  await _context.Employee.FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            Employee = employee;
            Positions = await _context.Position.OrderBy(p => p.Title).ToListAsync();
            var match = Positions.FirstOrDefault(p => p.Title == employee.Position);
            SelectedPositionId = match?.Id ?? 0;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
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

            _context.Attach(Employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(Employee.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employee.Any(e => e.Id == id);
        }
    }
}
