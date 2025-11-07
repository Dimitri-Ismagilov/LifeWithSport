using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Booking
{
    [Key]
    public int Id { get; set; }

    public int FacilityId { get; set; }

    public int TeamId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int CreatedById { get; set; }

    [ForeignKey("FacilityId")]
    public virtual Facility Facility { get; set; } = null!;

    [ForeignKey("TeamId")]
    public virtual Team Team { get; set; } = null!;

    [ForeignKey("CreatedById")]
    public virtual Person CreatedBy { get; set; } = null!;

    public virtual ICollection<Callout> Callouts { get; set; } = new List<Callout>();
}