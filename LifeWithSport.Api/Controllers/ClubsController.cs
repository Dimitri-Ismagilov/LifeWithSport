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
/// Controller for managing clubs
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SportManager")]
public class ClubsController : ControllerBase
{
    private readonly IClubService _clubService;
    private readonly IMapper _mapper;

    public ClubsController(IClubService clubService, IMapper mapper)
    {
        _clubService = clubService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all clubs
    /// </summary>
    /// <returns>List of clubs</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ClubDto>>> GetAllClubs()
    {
        var clubs = await _clubService.GetAllClubsAsync();
        var clubDtos = _mapper.Map<IEnumerable<ClubDto>>(clubs);
        return Ok(clubDtos);
    }

    /// <summary>
    /// Get a specific club by ID
    /// </summary>
    /// <param name="id">Club ID</param>
    /// <returns>Club details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ClubDto>> GetClub(int id)
    {
        var club = await _clubService.GetClubByIdAsync(id);
        if (club == null)
        {
            return NotFound();
        }

        var clubDto = _mapper.Map<ClubDto>(club);
        return Ok(clubDto);
    }

    /// <summary>
    /// Create a new club
    /// </summary>
    /// <param name="clubDto">Club data</param>
    /// <returns>Created club</returns>
    [HttpPost]
    public async Task<ActionResult<ClubDto>> CreateClub(ClubDto clubDto)
    {
        var club = _mapper.Map<Club>(clubDto);
        var createdClub = await _clubService.CreateClubAsync(club);
        var resultDto = _mapper.Map<ClubDto>(createdClub);

        return CreatedAtAction(nameof(GetClub), new { id = resultDto.Id }, resultDto);
    }

    /// <summary>
    /// Update an existing club
    /// </summary>
    /// <param name="id">Club ID</param>
    /// <param name="clubDto">Updated club data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClub(int id, ClubDto clubDto)
    {
        if (id != clubDto.Id)
        {
            return BadRequest();
        }

        var club = _mapper.Map<Club>(clubDto);
        await _clubService.UpdateClubAsync(club);
        return NoContent();
    }

    /// <summary>
    /// Delete a club
    /// </summary>
    /// <param name="id">Club ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClub(int id)
    {
        await _clubService.DeleteClubAsync(id);
        return NoContent();
    }
}