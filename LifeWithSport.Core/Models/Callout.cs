using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Callout
{
    [Key]
    public int Id { get; set; }

    public int BookingId { get; set; }

    public DateTime SentAt { get; set; }

    public string? Message { get; set; }

    [ForeignKey("BookingId")]
    public virtual Booking Booking { get; set; } = null!;

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}