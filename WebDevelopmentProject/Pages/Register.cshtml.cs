using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly WebDevelopmentProjectContext _context;

        public RegisterModel(WebDevelopmentProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Employee NewEmployee { get; set; } = new Employee();

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Ensure unique email
            if (await _context.Employee.AnyAsync(e => e.Email == NewEmployee.Email))
            {
                ModelState.AddModelError(string.Empty, "An account with that email already exists.");
                return Page();
            }

            // Ensure required fields are set
            NewEmployee.Role = "Employee";
            NewEmployee.CurrentBalance = NewEmployee.CurrentBalance; // keep defaults if provided
            NewEmployee.BaseSalary = NewEmployee.BaseSalary;
            _context.Employee.Add(NewEmployee);
            await _context.SaveChangesAsync();

            // Auto sign-in after registration
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, NewEmployee.FullName),
                new Claim(ClaimTypes.Email, NewEmployee.Email),
                new Claim(ClaimTypes.NameIdentifier, NewEmployee.Id.ToString()),
                new Claim(ClaimTypes.Role, NewEmployee.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToPage("/EmployeeDashboard");
        }
    }
}