using System.ComponentModel.DataAnnotations;

namespace LifeWithSport.Core.Models;

public class Person
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public int? BirthYear { get; set; }

    public string? Address { get; set; }

    public string? Allergies { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public PersonRole Role { get; set; }

    public virtual ICollection<PersonTeam> PersonTeams { get; set; } = new List<PersonTeam>();

    public virtual ICollection<GuardianChild> GuardianChildren { get; set; } = new List<GuardianChild>();

    public virtual ICollection<GuardianChild> GuardianOf { get; set; } = new List<GuardianChild>();
}