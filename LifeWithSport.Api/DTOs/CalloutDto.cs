using System;
using System.ComponentModel.DataAnnotations;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Callout entity
/// </summary>
public class CalloutDto
{
    /// <summary>
    /// Callout unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Booking identifier
    /// </summary>
    public int BookingId { get; set; }

    /// <summary>
    /// Date and time when the callout was sent
    /// </summary>
    public DateTime SentAt { get; set; }

    /// <summary>
    /// Callout message
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Facility name
    /// </summary>
    public string? FacilityName { get; set; }

    /// <summary>
    /// Team name
    /// </summary>
    public string? TeamName { get; set; }

    /// <summary>
    /// Booking start time
    /// </summary>
    public DateTime BookingStartTime { get; set; }

    /// <summary>
    /// Number of attendances recorded
    /// </summary>
    public int AttendanceCount { get; set; }
}

/// <summary>
/// DTO for creating a new callout
/// </summary>
public class CreateCalloutDto
{
    [Required]
    public int BookingId { get; set; }

    public string? Message { get; set; }
}

/// <summary>
/// DTO for RSVP to callout
/// </summary>
public class CalloutRsvpDto
{
    [Required]
    public int CalloutId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    public AttendanceStatus Status { get; set; }
}