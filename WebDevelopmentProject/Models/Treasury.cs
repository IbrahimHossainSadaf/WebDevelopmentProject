using System.ComponentModel.DataAnnotations;

namespace WebDevelopmentProject.Models;

public class Treasury
{
    [Key]
    public int Id { get; set; }

    [Required]
    public decimal CentralBalance { get; set; } = 0.00m;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}