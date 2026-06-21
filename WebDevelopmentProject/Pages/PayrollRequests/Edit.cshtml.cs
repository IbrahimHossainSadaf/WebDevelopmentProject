using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages.PayrollRequests
{
    public class EditModel : PageModel
    {
        private readonly WebDevelopmentProjectContext _context;

        public EditModel(WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WithdrawalRequest WithdrawalRequest { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var withdrawalrequest = await _context.WithdrawalRequest.FirstOrDefaultAsync(m => m.Id == id);
            if (withdrawalrequest == null) return NotFound();

            WithdrawalRequest = withdrawalrequest;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Load the request from DB with tracking
            var dbRequest = await _context.WithdrawalRequest
                .AsTracking()
                .FirstOrDefaultAsync(w => w.Id == WithdrawalRequest.Id);

            if (dbRequest == null) return NotFound();

            var previousStatus = dbRequest.Status;

            // Apply admin edits
            dbRequest.Status = WithdrawalRequest.Status;
            dbRequest.Bonus = WithdrawalRequest.Bonus;
            dbRequest.Deductions = WithdrawalRequest.Deductions;
            dbRequest.Amount = WithdrawalRequest.Amount;

            // If the request was changed to Approved, perform the simple treasury math
            if (!string.Equals(previousStatus, "Approved", System.StringComparison.OrdinalIgnoreCase) &&
                string.Equals(dbRequest.Status, "Approved", System.StringComparison.OrdinalIgnoreCase))
            {
                var totalPayout = dbRequest.Amount + dbRequest.Bonus - dbRequest.Deductions;

                if (totalPayout <= 0m)
                {
                    ModelState.AddModelError(string.Empty, "Computed payout must be greater than zero.");
                    return Page();
                }

                var treasury = await _context.Treasury.FirstOrDefaultAsync();
                if (treasury == null)
                {
                    ModelState.AddModelError(string.Empty, "Treasury record not found.");
                    return Page();
                }

                if (treasury.CentralBalance < totalPayout)
                {
                    ModelState.AddModelError(string.Empty, "Insufficient funds in the company treasury.");
                    return Page();
                }

                // Basic math: debit treasury, credit employee, save
                treasury.CentralBalance -= totalPayout;
                treasury.LastUpdated = System.DateTime.UtcNow;
                _context.Treasury.Update(treasury);

                var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == dbRequest.EmployeeId);
                if (employee == null)
                {
                    ModelState.AddModelError(string.Empty, "Target employee not found.");
                    return Page();
                }

                employee.CurrentBalance += totalPayout;
                _context.Employee.Update(employee);

                // Persist updated request + balances
                _context.WithdrawalRequest.Update(dbRequest);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WithdrawalRequestExists(dbRequest.Id)) return NotFound();
                    throw;
                }
            }
            else
            {
                // No approval transition — simply save the edited request
                _context.WithdrawalRequest.Update(dbRequest);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WithdrawalRequestExists(dbRequest.Id)) return NotFound();
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool WithdrawalRequestExists(int id)
        {
            return _context.WithdrawalRequest.Any(e => e.Id == id);
        }
    }
}