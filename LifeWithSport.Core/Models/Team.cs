using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Team
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Type { get; set; }

    public int AgeGroupId { get; set; }

    [ForeignKey("AgeGroupId")]
    public virtual AgeGroup AgeGroup { get; set; } = null!;

    public virtual ICollection<PersonTeam> PersonTeams { get; set; } = new List<PersonTeam>();

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}