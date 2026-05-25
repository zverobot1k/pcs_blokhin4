using System.ComponentModel.DataAnnotations;

namespace TourGuide.Models;

public class City
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Region { get; set; } = string.Empty;

    public int Population { get; set; }

    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    public string FullDescription { get; set; } = string.Empty;

    public string History { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(255)]
    public string CoatOfArmsUrl { get; set; } = string.Empty;

    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
