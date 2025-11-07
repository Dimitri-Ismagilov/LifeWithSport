using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class AgeGroup
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Code { get; set; } = string.Empty;

    public string? Name { get; set; }

    public int? MinBirthYear { get; set; }

    public int? MaxBirthYear { get; set; }

    public int SportId { get; set; }

    [ForeignKey("SportId")]
    public virtual Sport Sport { get; set; } = null!;

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();
}