using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebDevelopmentProject.Data;
using WebDevelopmentProject.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 1. Add Razor Pages support
builder.Services.AddRazorPages(options =>
{
    // Lock down folders by role
    options.Conventions.AuthorizeFolder("/ManageEmployees", "RequireAdminRole");
    options.Conventions.AuthorizeFolder("/CompanyTreasury", "RequireAdminRole");
    options.Conventions.AuthorizeFolder("/PayrollRequests", "RequireAdminRole");
    options.Conventions.AuthorizeFolder("/ManagePositions", "RequireAdminRole");
    options.Conventions.AuthorizeFolder("/EmployeeDashboard", "RequireEmployeeRole");
});

// 2. Add Database Context Configuration
builder.Services.AddDbContext<WebDevelopmentProjectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebDevelopmentProjectContext")
    ?? throw new InvalidOperationException("Connection string not found.")));

// 3. Add Lightweight Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
    });

// 4. Define Policies based on our DB Roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireEmployeeRole", policy => policy.RequireRole("Employee"));
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Automatic DB Creation Check + seeding sensible startup data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<WebDevelopmentProjectContext>();
        // In development, recreate DB to ensure schema changes (positions etc.) are applied.
        // WARNING: This will delete existing data in development only.
        var env = services.GetRequiredService<IHostEnvironment>();
        if (env.IsDevelopment())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }
        else
        {
            context.Database.EnsureCreated();
        }

        // Seed an initial Admin so you aren't locked out!
        if (!context.Employee.Any(e => e.Role == "Admin"))
        {
            context.Employee.Add(new Employee
            {
                Email = "admin@company.com",
                Password = "admin123",
                FullName = "System Administrator",
                Role = "Admin",
                Position = "Executive",
                BaseSalary = 0m,
                CurrentBalance = 0m
            });
            context.SaveChanges();
        }

        // Seed a sample Employee for quick testing
        if (!context.Employee.Any(e => e.Email == "employee@company.com"))
        {
            context.Employee.Add(new Employee
            {
                Email = "employee@company.com",
                Password = "employee123",
                FullName = "Jane Employee",
                Role = "Employee",
                Position = "Staff",
                BaseSalary = 50000m,
                CurrentBalance = 1000.00m
            });
            context.SaveChanges();
        }

        // Ensure there is a Treasury row to debit from
        if (!context.Treasury.Any())
        {
            context.Treasury.Add(new Treasury
            {
                CentralBalance = 10000.00m,
                LastUpdated = DateTime.UtcNow
            });
            context.SaveChanges();
        }

        // Optionally seed a pending withdrawal request to test approvals
        if (!context.WithdrawalRequest.Any())
        {
            var employee = context.Employee.FirstOrDefault(e => e.Email == "employee@company.com");
            if (employee != null)
            {
                context.WithdrawalRequest.Add(new WithdrawalRequest
                {
                    EmployeeId = employee.Id,
                    Amount = 250.00m,
                    Bonus = 0.00m,
                    Deductions = 0.00m,
                    RequestDate = DateTime.UtcNow,
                    Status = "Pending"
                });
                context.SaveChanges();
            }
        }

        // Seed default job positions with fixed salaries
        if (!context.Position.Any())
        {
            context.Position.AddRange(
                new Position { Title = "Intern", Salary = 30000m },
                new Position { Title = "Junior Developer", Salary = 45000m },
                new Position { Title = "Senior Developer", Salary = 85000m },
                new Position { Title = "Manager", Salary = 105000m },
                new Position { Title = "CFO", Salary = 180000m }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred setting up the DB.");
    }
}

app.Run();