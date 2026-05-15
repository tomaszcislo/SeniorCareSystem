using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class TransportRequest
{
    public int Id { get; set; }

    [Required]
    public string AddressFrom { get; set; } = string.Empty;

    [Required]
    public string AddressTo { get; set; } = string.Empty;

    [Required]
    public DateTime PickupTime { get; set; }

    public int UserId { get; set; }

}
