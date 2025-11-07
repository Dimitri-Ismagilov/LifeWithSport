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
/// Controller for managing callouts and attendance tracking
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Coach,SportManager")]
public class CalloutsController : ControllerBase
{
    private readonly ICalloutService _calloutService;
    private readonly IMapper _mapper;

    public CalloutsController(ICalloutService calloutService, IMapper mapper)
    {
        _calloutService = calloutService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all callouts
    /// </summary>
    /// <returns>List of all callouts</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CalloutDto>>> GetAllCallouts()
    {
        var callouts = await _calloutService.GetAllCalloutsAsync();
        var calloutDtos = _mapper.Map<IEnumerable<CalloutDto>>(callouts);
        return Ok(calloutDtos);
    }

    /// <summary>
    /// Get callouts by booking
    /// </summary>
    /// <param name="bookingId">Booking ID</param>
    /// <returns>List of callouts for the booking</returns>
    [HttpGet("booking/{bookingId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CalloutDto>>> GetCalloutsByBooking(int bookingId)
    {
        var callouts = await _calloutService.GetCalloutsByBookingAsync(bookingId);
        var calloutDtos = _mapper.Map<IEnumerable<CalloutDto>>(callouts);
        return Ok(calloutDtos);
    }

    /// <summary>
    /// Get a specific callout by ID
    /// </summary>
    /// <param name="id">Callout ID</param>
    /// <returns>Callout details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CalloutDto>> GetCallout(int id)
    {
        var callout = await _calloutService.GetCalloutByIdAsync(id);
        if (callout == null)
        {
            return NotFound();
        }

        var calloutDto = _mapper.Map<CalloutDto>(callout);
        return Ok(calloutDto);
    }

    /// <summary>
    /// Create a new callout
    /// </summary>
    /// <param name="calloutDto">Callout data</param>
    /// <returns>Created callout</returns>
    [HttpPost]
    public async Task<ActionResult<CalloutDto>> CreateCallout(CreateCalloutDto calloutDto)
    {
        var callout = _mapper.Map<Callout>(calloutDto);
        var createdCallout = await _calloutService.CreateCalloutAsync(callout);
        var resultDto = _mapper.Map<CalloutDto>(createdCallout);

        return CreatedAtAction(nameof(GetCallout), new { id = resultDto.Id }, resultDto);
    }

    /// <summary>
    /// Update an existing callout
    /// </summary>
    /// <param name="id">Callout ID</param>
    /// <param name="calloutDto">Updated callout data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCallout(int id, CalloutDto calloutDto)
    {
        if (id != calloutDto.Id)
        {
            return BadRequest();
        }

        var callout = _mapper.Map<Callout>(calloutDto);
        await _calloutService.UpdateCalloutAsync(callout);
        return NoContent();
    }

    /// <summary>
    /// Send a callout (update sent timestamp)
    /// </summary>
    /// <param name="id">Callout ID</param>
    /// <returns>No content</returns>
    [HttpPost("{id}/send")]
    public async Task<IActionResult> SendCallout(int id)
    {
        await _calloutService.SendCalloutAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Record attendance response (RSVP)
    /// </summary>
    /// <param name="rsvpDto">RSVP data</param>
    /// <returns>No content</returns>
    [HttpPost("rsvp")]
    [AllowAnonymous] // Allow players/guardians to respond to callouts
    public async Task<IActionResult> RecordAttendance(CalloutRsvpDto rsvpDto)
    {
        // Note: This would need additional implementation in the service layer
        // For now, just return success
        return NoContent();
    }

    /// <summary>
    /// Delete a callout
    /// </summary>
    /// <param name="id">Callout ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCallout(int id)
    {
        await _calloutService.DeleteCalloutAsync(id);
        return NoContent();
    }
}