using System.Security.Claims;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages
{
    [Authorize(Policy = "RequireEmployeeRole")]
    public class EmployeeDashboardModel : PageModel
    {
        private readonly WebDevelopmentProjectContext _context;

        public EmployeeDashboardModel(WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        public Employee EmployeeProfile { get; set; } = default!;

        public IList<WithdrawalRequest> Requests { get; set; } = new List<WithdrawalRequest>();

        [BindProperty]
        public WithdrawalRequest NewRequest { get; set; } = new WithdrawalRequest();

        public async Task<IActionResult> OnGetAsync()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var employeeId))
            {
                return Challenge();
            }

            var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId);
            if (employee == null) return NotFound();

            EmployeeProfile = employee;
            Requests = await _context.WithdrawalRequest
                .Where(r => r.EmployeeId == employeeId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var employeeId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                EmployeeProfile = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId)
                                  ?? throw new InvalidOperationException("Employee not found");
                Requests = await _context.WithdrawalRequest
                    .Where(r => r.EmployeeId == employeeId)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();
                return Page();
            }

            if (NewRequest.Amount <= 0m)
            {
                ModelState.AddModelError(nameof(NewRequest.Amount), "Amount must be greater than zero.");
                EmployeeProfile = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId)
                                  ?? throw new InvalidOperationException("Employee not found");
                Requests = await _context.WithdrawalRequest
                    .Where(r => r.EmployeeId == employeeId)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();
                return Page();
            }

            var request = new WithdrawalRequest
            {
                EmployeeId = employeeId,
                Amount = NewRequest.Amount,
                Bonus = 0.00m,
                Deductions = 0.00m,
                RequestDate = DateTime.UtcNow,
                Status = "Pending"
            };

            _context.WithdrawalRequest.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}