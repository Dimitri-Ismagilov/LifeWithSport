using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class GuardianChild
{
    [Key, Column(Order = 0)]
    public int GuardianId { get; set; }

    [Key, Column(Order = 1)]
    public int ChildId { get; set; }

    [ForeignKey("GuardianId")]
    public virtual Person Guardian { get; set; } = null!;

    [ForeignKey("ChildId")]
    public virtual Person Child { get; set; } = null!;
}