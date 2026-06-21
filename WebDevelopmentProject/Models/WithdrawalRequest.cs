using System.ComponentModel.DataAnnotations;

namespace WebDevelopmentProject.Models;

public class WithdrawalRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public decimal Amount { get; set; }

    public decimal Bonus { get; set; } = 0.00m;

    public decimal Deductions { get; set; } = 0.00m;

    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Required]
    public string Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"
}