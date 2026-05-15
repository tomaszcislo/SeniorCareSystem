using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class MedicationReminder
{
    public int Id { get; set; }

    [Required]
    [MinLength(2)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    public string Dosage { get; set; } = string.Empty;

    [Required]
    public DateTime ReminderTime { get; set; }

    public string? Notes { get; set; } = string.Empty;

    public int UserId { get; set; }

}
