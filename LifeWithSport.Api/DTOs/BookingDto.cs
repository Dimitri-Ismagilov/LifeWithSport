using System;
using System.ComponentModel.DataAnnotations;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Booking entity
/// </summary>
public class BookingDto
{
    /// <summary>
    /// Booking unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Facility identifier
    /// </summary>
    public int FacilityId { get; set; }

    /// <summary>
    /// Facility name
    /// </summary>
    public string? FacilityName { get; set; }

    /// <summary>
    /// Team identifier
    /// </summary>
    public int TeamId { get; set; }

    /// <summary>
    /// Team name
    /// </summary>
    public string? TeamName { get; set; }

    /// <summary>
    /// Booking start time
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Booking end time
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// Person who created the booking
    /// </summary>
    public int CreatedById { get; set; }

    /// <summary>
    /// Creator's name
    /// </summary>
    public string? CreatedByName { get; set; }

    /// <summary>
    /// Duration in hours (computed property)
    /// </summary>
    public double DurationHours => (EndTime - StartTime).TotalHours;
}

/// <summary>
/// DTO for creating a new booking
/// </summary>
public class CreateBookingDto
{
    [Required]
    public int FacilityId { get; set; }

    [Required]
    public int TeamId { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }
}

/// <summary>
/// DTO for checking booking conflicts
/// </summary>
public class BookingConflictDto
{
    public int FacilityId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}