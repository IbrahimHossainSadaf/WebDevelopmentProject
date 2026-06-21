using System.ComponentModel.DataAnnotations;

namespace WebDevelopmentProject.Models;

public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty; // Keep plain or plain-text for basic assignment setup

    [Required]
    public string FullName { get; set; } = string.Empty;

    public string Position { get; set; } = "Unassigned";

    public decimal BaseSalary { get; set; } = 0.00m;

    public decimal CurrentBalance { get; set; } = 0.00m;

    [Required]
    public string Role { get; set; } = "Employee"; // "Admin" or "Employee"
}