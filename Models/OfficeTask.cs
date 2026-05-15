using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class OfficeTask
{
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    public string TaskName { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    public string? Description { get; set; } = string.Empty;

    public int UserId { get; set; }

}
