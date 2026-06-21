using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly WebDevelopmentProjectContext _context;

    public IndexModel(ILogger<IndexModel> logger, WebDevelopmentProjectContext context)
    {
        _logger = logger;
        _context = context;
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    // For display
    public Employee? EmployeeProfile { get; set; }

    [BindProperty]
    public ProfileInput? Profile { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public class ProfileInput
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Position")]
        public string? Position { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Password (leave blank to keep current)")]
        public string? Password { get; set; }
    }

    public async Task OnGetAsync()
    {
        if (!IsAuthenticated)
        {
            return;
        }

        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var employeeId))
        {
            return;
        }

        EmployeeProfile = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId);
        if (EmployeeProfile != null)
        {
            Profile = new ProfileInput
            {
                Id = EmployeeProfile.Id,
                FullName = EmployeeProfile.FullName,
                Position = EmployeeProfile.Position
            };
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!IsAuthenticated)
        {
            return RedirectToPage("/Login");
        }

        if (Profile == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid profile data.");
            return Page();
        }

        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var employeeId))
        {
            return RedirectToPage("/Login");
        }

        if (employeeId != Profile.Id)
        {
            return Forbid();
        }

        var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == Profile.Id);
        if (employee == null)
        {
            return NotFound();
        }

        // Update allowed fields only
        employee.FullName = Profile.FullName;
        employee.Position = Profile.Position ?? employee.Position;

        if (!string.IsNullOrWhiteSpace(Profile.Password))
        {
            employee.Password = Profile.Password; // plain-text per project scope
        }

        _context.Employee.Update(employee);
        await _context.SaveChangesAsync();

        StatusMessage = "Profile updated.";

        return RedirectToPage();
    }
}
