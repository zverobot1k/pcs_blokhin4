using System.ComponentModel.DataAnnotations;

namespace TourGuide.Models;

public class Attraction
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string History { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(50)]
    public string WorkingHours { get; set; } = string.Empty;

    public decimal? TicketPrice { get; set; }

    [MaxLength(100)]
    public string Currency { get; set; } = "RUB";

    public int CityId { get; set; }

    public City? City { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
