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
/// Controller for managing memberships
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SportManager")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipService _membershipService;
    private readonly IMapper _mapper;

    public MembershipsController(IMembershipService membershipService, IMapper mapper)
    {
        _membershipService = membershipService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all memberships
    /// </summary>
    /// <returns>List of all memberships</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<MembershipDto>>> GetAllMemberships()
    {
        var memberships = await _membershipService.GetAllMembershipsAsync();
        var membershipDtos = _mapper.Map<IEnumerable<MembershipDto>>(memberships);
        return Ok(membershipDtos);
    }

    /// <summary>
    /// Get memberships by person
    /// </summary>
    /// <param name="personId">Person ID</param>
    /// <returns>List of memberships for the person</returns>
    [HttpGet("person/{personId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<MembershipDto>>> GetMembershipsByPerson(int personId)
    {
        var memberships = await _membershipService.GetMembershipsByPersonAsync(personId);
        var membershipDtos = _mapper.Map<IEnumerable<MembershipDto>>(memberships);
        return Ok(membershipDtos);
    }

    /// <summary>
    /// Get memberships by club
    /// </summary>
    /// <param name="clubId">Club ID</param>
    /// <returns>List of memberships for the club</returns>
    [HttpGet("club/{clubId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<MembershipDto>>> GetMembershipsByClub(int clubId)
    {
        var memberships = await _membershipService.GetMembershipsByClubAsync(clubId);
        var membershipDtos = _mapper.Map<IEnumerable<MembershipDto>>(memberships);
        return Ok(membershipDtos);
    }

    /// <summary>
    /// Get a specific membership by ID
    /// </summary>
    /// <param name="id">Membership ID</param>
    /// <returns>Membership details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<MembershipDto>> GetMembership(int id)
    {
        var membership = await _membershipService.GetMembershipByIdAsync(id);
        if (membership == null)
        {
            return NotFound();
        }

        var membershipDto = _mapper.Map<MembershipDto>(membership);
        return Ok(membershipDto);
    }

    /// <summary>
    /// Create a new membership
    /// </summary>
    /// <param name="membershipDto">Membership data</param>
    /// <returns>Created membership</returns>
    [HttpPost]
    public async Task<ActionResult<MembershipDto>> CreateMembership(CreateMembershipDto membershipDto)
    {
        var membership = _mapper.Map<Membership>(membershipDto);
        var createdMembership = await _membershipService.CreateMembershipAsync(membership);
        var resultDto = _mapper.Map<MembershipDto>(createdMembership);

        return CreatedAtAction(nameof(GetMembership), new { id = resultDto.Id }, resultDto);
    }

    /// <summary>
    /// Update an existing membership
    /// </summary>
    /// <param name="id">Membership ID</param>
    /// <param name="membershipDto">Updated membership data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMembership(int id, MembershipDto? membershipDto)
    {
        if (membershipDto == null)
        {
            return BadRequest();
        }

        if (id != membershipDto.Id)
        {
            return BadRequest();
        }

        var membership = _mapper.Map<Membership>(membershipDto);
        await _membershipService.UpdateMembershipAsync(membership);
        return NoContent();
    }

    /// <summary>
    /// Update membership payment status
    /// </summary>
    /// <param name="id">Membership ID</param>
    /// <param name="statusDto">Status update data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateMembershipStatus(int id, UpdateMembershipStatusDto? statusDto)
    {
        if (statusDto == null)
        {
            return BadRequest();
        }

        var existingMembership = await _membershipService.GetMembershipByIdAsync(id);
        if (existingMembership == null)
        {
            return NotFound();
        }

        var updatedMembership = _mapper.Map(statusDto, existingMembership);
        await _membershipService.UpdateMembershipAsync(updatedMembership);
        return NoContent();
    }

    /// <summary>
    /// Delete a membership
    /// </summary>
    /// <param name="id">Membership ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMembership(int id)
    {
        await _membershipService.DeleteMembershipAsync(id);
        return NoContent();
    }
}