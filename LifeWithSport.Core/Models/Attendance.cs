using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Attendance
{
    [Key]
    public int Id { get; set; }

    public int CalloutId { get; set; }

    public int PersonId { get; set; }

    public AttendanceStatus Status { get; set; }

    [ForeignKey("CalloutId")]
    public virtual Callout Callout { get; set; } = null!;

    [ForeignKey("PersonId")]
    public virtual Person Person { get; set; } = null!;
}