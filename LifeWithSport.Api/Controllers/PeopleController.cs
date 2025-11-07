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
/// Controller for managing people (players, coaches, guardians, etc.)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Coach,SportManager")]
public class PeopleController : ControllerBase
{
    private readonly IPersonService _personService;
    private readonly IMapper _mapper;

    public PeopleController(IPersonService personService, IMapper mapper)
    {
        _personService = personService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all people
    /// </summary>
    /// <returns>List of people</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PersonDto>>> GetAllPeople()
    {
        try
        {
            var people = await _personService.GetAllPersonsAsync();
            var personDtos = _mapper.Map<IEnumerable<PersonDto>>(people);
            return Ok(personDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Get people by role
    /// </summary>
    /// <param name="role">Person role (Player, Coach, Guardian, SportManager, Admin)</param>
    /// <returns>List of people with the specified role</returns>
    [HttpGet("role/{role}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PersonDto>>> GetPeopleByRole(PersonRole role)
    {
        try
        {
            var people = await _personService.GetPersonsByRoleAsync(role);
            var personDtos = _mapper.Map<IEnumerable<PersonDto>>(people);
            return Ok(personDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Get a specific person by ID
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <returns>Person details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<PersonDto>> GetPerson(int id)
    {
        try
        {
            var person = await _personService.GetPersonByIdAsync(id);
            if (person == null)
            {
                return NotFound();
            }

            var personDto = _mapper.Map<PersonDto>(person);
            return Ok(personDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Create a new person
    /// </summary>
    /// <param name="personDto">Person data</param>
    /// <returns>Created person</returns>
    [HttpPost]
    public async Task<ActionResult<PersonDto>> CreatePerson(CreatePersonDto personDto)
    {
        try
        {
            var person = _mapper.Map<Person>(personDto);
            var createdPerson = await _personService.CreatePersonAsync(person);
            var resultDto = _mapper.Map<PersonDto>(createdPerson);

            return CreatedAtAction(nameof(GetPerson), new { id = resultDto.Id }, resultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Update an existing person
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <param name="personDto">Updated person data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePerson(int id, PersonDto personDto)
    {
        try
        {
            if (id != personDto.Id)
            {
                return BadRequest();
            }

            var person = _mapper.Map<Person>(personDto);
            await _personService.UpdatePersonAsync(person);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Update person contact information
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <param name="contactDto">Updated contact information</param>
    /// <returns>No content</returns>
    [HttpPut("{id}/contact")]
    [AllowAnonymous] // Allow users to update their own contact info
    public async Task<IActionResult> UpdatePersonContact(int id, UpdatePersonContactDto contactDto)
    {
        try
        {
            var existingPerson = await _personService.GetPersonByIdAsync(id);
            if (existingPerson == null)
            {
                return NotFound();
            }

            var updatedPerson = _mapper.Map(contactDto, existingPerson);
            await _personService.UpdatePersonAsync(updatedPerson);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Delete a person
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id)
    {
        try
        {
            await _personService.DeletePersonAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}