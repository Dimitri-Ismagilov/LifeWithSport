using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;
using LifeWithSport.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LifeWithSport.Api.Controllers;

/// <summary>
/// Controller for managing facility bookings
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Coach,SportManager")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IMapper _mapper;

    public BookingsController(IBookingService bookingService, IMapper mapper)
    {
        _bookingService = bookingService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all bookings
    /// </summary>
    /// <returns>List of all bookings</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings()
    {
        try
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
            return Ok(bookingDtos.ToList());
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Get bookings by facility within a date range
    /// </summary>
    /// <param name="facilityId">Facility ID</param>
    /// <param name="from">Start date</param>
    /// <param name="to">End date</param>
    /// <returns>List of bookings for the facility</returns>
    [HttpGet("facility/{facilityId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingsByFacility(
        int facilityId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        var bookings = await _bookingService.GetBookingsByFacilityAsync(facilityId, from, to);
        var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
        return Ok(bookingDtos);
    }

    /// <summary>
    /// Get bookings by team
    /// </summary>
    /// <param name="teamId">Team ID</param>
    /// <returns>List of bookings for the team</returns>
    [HttpGet("team/{teamId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingsByTeam(int teamId)
    {
        var bookings = await _bookingService.GetBookingsByTeamAsync(teamId);
        var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
        return Ok(bookingDtos);
    }

    /// <summary>
    /// Get a specific booking by ID
    /// </summary>
    /// <param name="id">Booking ID</param>
    /// <returns>Booking details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        var bookingDto = _mapper.Map<BookingDto>(booking);
        return Ok(bookingDto);
    }

    /// <summary>
    /// Check for booking conflicts
    /// </summary>
    /// <param name="conflictDto">Conflict check parameters</param>
    /// <returns>True if conflict exists, false otherwise</returns>
    [HttpPost("check-conflict")]
    [AllowAnonymous]
    public async Task<ActionResult<bool>> CheckBookingConflict(BookingConflictDto conflictDto)
    {
        var hasConflict = await _bookingService.HasBookingConflictAsync(
            conflictDto.FacilityId,
            conflictDto.StartTime,
            conflictDto.EndTime);

        return Ok(hasConflict);
    }

    /// <summary>
    /// Create a new booking
    /// </summary>
    /// <param name="bookingDto">Booking data</param>
    /// <returns>Created booking</returns>
    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingDto bookingDto)
    {
        // Check for conflicts before creating
        var hasConflict = await _bookingService.HasBookingConflictAsync(
            bookingDto.FacilityId,
            bookingDto.StartTime,
            bookingDto.EndTime);

        if (hasConflict)
        {
            return BadRequest("Booking conflict detected. The facility is already booked for this time.");
        }

        var booking = _mapper.Map<Booking>(bookingDto);
        var createdBooking = await _bookingService.CreateBookingAsync(booking);
        var resultDto = _mapper.Map<BookingDto>(createdBooking);

        return CreatedAtAction(nameof(GetBooking), new { id = resultDto.Id }, resultDto);
    }

    /// <summary>
    /// Cancel a booking
    /// </summary>
    /// <param name="id">Booking ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        await _bookingService.CancelBookingAsync(id);
        return NoContent();
    }
}