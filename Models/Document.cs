using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Document
{
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty; // np. "Recepta", "Skierowanie", "Pismo urzędowe"

    [Required]
    public DateTime IssueDate { get; set; }

    public string Description { get; set; } = string.Empty;

    // Na razie tylko link lub nazwa pliku — bez uploadu
    public string FileName { get; set; } = string.Empty;

    public int UserId { get; set; }

}
