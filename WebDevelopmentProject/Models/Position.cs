using System.ComponentModel.DataAnnotations;

namespace WebDevelopmentProject.Models;

public class Position
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public decimal Salary { get; set; } = 0.00m;
}
