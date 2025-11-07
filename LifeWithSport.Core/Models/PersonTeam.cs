using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class PersonTeam
{
    [Key, Column(Order = 0)]
    public int PersonId { get; set; }

    [Key, Column(Order = 1)]
    public int TeamId { get; set; }

    public string? RoleInTeam { get; set; }

    [ForeignKey("PersonId")]
    public virtual Person Person { get; set; } = null!;

    [ForeignKey("TeamId")]
    public virtual Team Team { get; set; } = null!;
}