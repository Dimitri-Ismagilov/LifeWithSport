using System.ComponentModel.DataAnnotations;

namespace LifeWithSport.Core.Models;

public class Club
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? ContactEmail { get; set; }

    public string? PhoneNumber { get; set; }

    public virtual ICollection<Sport> Sports { get; set; } = new List<Sport>();
}