using System.ComponentModel.DataAnnotations;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Person entity
/// </summary>
public class PersonDto
{
    /// <summary>
    /// Person unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Person's first name (required)
    /// </summary>
    [Required]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Person's last name (required)
    /// </summary>
    [Required]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Person's birth year
    /// </summary>
    public int? BirthYear { get; set; }

    /// <summary>
    /// Person's address
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Allergies information
    /// </summary>
    public string? Allergies { get; set; }

    /// <summary>
    /// Email address
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Phone number
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Person's role in the system
    /// </summary>
    public PersonRole Role { get; set; }

    /// <summary>
    /// Full name (computed property)
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}

/// <summary>
/// DTO for creating a new person
/// </summary>
public class CreatePersonDto
{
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
}

/// <summary>
/// DTO for updating person contact information
/// </summary>
public class UpdatePersonContactDto
{
    public string? Address { get; set; }

    public string? Allergies { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }
}