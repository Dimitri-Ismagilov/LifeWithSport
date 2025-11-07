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
/// Controller for managing teams
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Coach,SportManager")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;
    private readonly IMapper _mapper;

    public TeamsController(ITeamService teamService, IMapper mapper)
    {
        _teamService = teamService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all teams
    /// </summary>
    /// <returns>List of teams</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TeamDto>>> GetAllTeams()
    {
        var teams = await _teamService.GetAllTeamsAsync();
        var teamDtos = _mapper.Map<IEnumerable<TeamDto>>(teams);
        return Ok(teamDtos);
    }

    /// <summary>
    /// Get teams by age group
    /// </summary>
    /// <param name="ageGroupId">Age group ID</param>
    /// <returns>List of teams in the specified age group</returns>
    [HttpGet("agegroup/{ageGroupId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TeamDto>>> GetTeamsByAgeGroup(int ageGroupId)
    {
        var teams = await _teamService.GetTeamsByAgeGroupAsync(ageGroupId);
        var teamDtos = _mapper.Map<IEnumerable<TeamDto>>(teams);
        return Ok(teamDtos);
    }

    /// <summary>
    /// Get a specific team by ID
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>Team details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TeamDto>> GetTeam(int id)
    {
        var team = await _teamService.GetTeamByIdAsync(id);
        if (team == null)
        {
            return NotFound();
        }

        var teamDto = _mapper.Map<TeamDto>(team);
        return Ok(teamDto);
    }

    /// <summary>
    /// Get team members
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>List of team members</returns>
    [HttpGet("{id}/members")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PersonDto>>> GetTeamMembers(int id)
    {
        var members = await _teamService.GetTeamMembersAsync(id);
        var memberDtos = _mapper.Map<IEnumerable<PersonDto>>(members);
        return Ok(memberDtos);
    }

    /// <summary>
    /// Create a new team
    /// </summary>
    /// <param name="teamDto">Team data</param>
    /// <returns>Created team</returns>
    [HttpPost]
    public async Task<ActionResult<TeamDto>> CreateTeam(TeamDto teamDto)
    {
        var team = _mapper.Map<Team>(teamDto);
        var createdTeam = await _teamService.CreateTeamAsync(team);
        var resultDto = _mapper.Map<TeamDto>(createdTeam);

        return CreatedAtAction(nameof(GetTeam), new { id = resultDto.Id }, resultDto);
    }

    /// <summary>
    /// Update an existing team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <param name="teamDto">Updated team data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTeam(int id, TeamDto teamDto)
    {
        if (id != teamDto.Id)
        {
            return BadRequest();
        }

        var team = _mapper.Map<Team>(teamDto);
        await _teamService.UpdateTeamAsync(team);
        return NoContent();
    }

    /// <summary>
    /// Delete a team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeam(int id)
    {
        await _teamService.DeleteTeamAsync(id);
        return NoContent();
    }
}