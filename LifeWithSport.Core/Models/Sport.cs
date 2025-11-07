using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Sport
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public int ClubId { get; set; }

    [ForeignKey("ClubId")]
    public virtual Club Club { get; set; } = null!;

    public virtual ICollection<AgeGroup> AgeGroups { get; set; } = new List<AgeGroup>();
}