using System.ComponentModel.DataAnnotations;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Club entity
/// </summary>
public class ClubDto
{
    /// <summary>
    /// Club unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Club name (required)
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Club address
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Contact email address
    /// </summary>
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Number of sports in the club
    /// </summary>
    public int SportsCount { get; set; }
}