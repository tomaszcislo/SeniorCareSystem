using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class UserProfile
{
    public int Id { get; set; }

    [Required]
    [MinLength(2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Range(60, 120, ErrorMessage = "Age must be at least 60.")]
    public int Age { get; set; }

    [Required]
    [MinLength(5)]
    public string Address { get; set; } = string.Empty;

    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string EmergencyContactName { get; set; } = string.Empty;

    [Phone]
    public string EmergencyContactPhone { get; set; } = string.Empty;

    public int UserId { get; set; }

}
