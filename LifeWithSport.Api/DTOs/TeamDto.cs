using System.ComponentModel.DataAnnotations;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Team entity
/// </summary>
public class TeamDto
{
    /// <summary>
    /// Team unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Team name (required)
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Team type (e.g., "A-Lag", "Junior")
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Age group identifier
    /// </summary>
    public int AgeGroupId { get; set; }

    /// <summary>
    /// Age group name
    /// </summary>
    public string? AgeGroupName { get; set; }

    /// <summary>
    /// Sport name
    /// </summary>
    public string? SportName { get; set; }

    /// <summary>
    /// Number of team members
    /// </summary>
    public int MemberCount { get; set; }
}