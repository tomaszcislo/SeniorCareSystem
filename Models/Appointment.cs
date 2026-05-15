using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Doctor { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    public int UserId { get; set; }

}
