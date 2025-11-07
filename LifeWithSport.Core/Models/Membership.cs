using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeWithSport.Core.Models;

public class Membership
{
    [Key]
    public int Id { get; set; }

    public int PersonId { get; set; }

    public int ClubId { get; set; }

    public decimal Amount { get; set; }

    public DateTime DueDate { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    [ForeignKey("PersonId")]
    public virtual Person Person { get; set; } = null!;

    [ForeignKey("ClubId")]
    public virtual Club Club { get; set; } = null!;
}