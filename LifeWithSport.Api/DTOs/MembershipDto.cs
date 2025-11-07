using System;
using System.ComponentModel.DataAnnotations;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Api.DTOs;

/// <summary>
/// Data Transfer Object for Membership entity
/// </summary>
public class MembershipDto
{
    /// <summary>
    /// Membership unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Person identifier
    /// </summary>
    public int PersonId { get; set; }

    /// <summary>
    /// Person's full name
    /// </summary>
    public string? PersonName { get; set; }

    /// <summary>
    /// Club identifier
    /// </summary>
    public int ClubId { get; set; }

    /// <summary>
    /// Club name
    /// </summary>
    public string? ClubName { get; set; }

    /// <summary>
    /// Membership fee amount
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Payment due date
    /// </summary>
    public DateTime DueDate { get; set; }

    /// <summary>
    /// Payment status
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// Days until due date (computed property)
    /// </summary>
    public int DaysUntilDue => (DueDate - DateTime.UtcNow).Days;
}

/// <summary>
/// DTO for creating a new membership
/// </summary>
public class CreateMembershipDto
{
    [Required]
    public int PersonId { get; set; }

    [Required]
    public int ClubId { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
}

/// <summary>
/// DTO for updating membership payment status
/// </summary>
public class UpdateMembershipStatusDto
{
    [Required]
    public PaymentStatus PaymentStatus { get; set; }
}