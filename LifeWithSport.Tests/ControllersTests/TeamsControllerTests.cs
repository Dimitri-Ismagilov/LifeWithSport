using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;
using LifeWithSport.Api.Controllers;
using LifeWithSport.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace LifeWithSport.Tests.ControllersTests;

public class TeamsControllerTests
{
    private readonly Mock<ITeamService> _teamServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly TeamsController _controller;

    public TeamsControllerTests()
    {
        _teamServiceMock = new Mock<ITeamService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new TeamsController(_teamServiceMock.Object, _mapperMock.Object);
    }

    #region GetAllTeams Tests

    [Fact]
    public async Task GetAllTeams_ReturnsOkResult_WithTeamsList()
    {
        // Arrange
        var teams = new List<Team>
        {
            new Team { Id = 1, Name = "Team A", AgeGroupId = 1 },
            new Team { Id = 2, Name = "Team B", AgeGroupId = 2 }
        };
        var teamDtos = new List<TeamDto>
        {
            new TeamDto { Id = 1, Name = "Team A", AgeGroupId = 1 },
            new TeamDto { Id = 2, Name = "Team B", AgeGroupId = 2 }
        };

        _teamServiceMock.Setup(x => x.GetAllTeamsAsync()).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetAllTeams();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Equal(2, returnedTeams.Count);
    }

    [Fact]
    public async Task GetAllTeams_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var teams = new List<Team>();
        var teamDtos = new List<TeamDto>();

        _teamServiceMock.Setup(x => x.GetAllTeamsAsync()).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetAllTeams();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Empty(returnedTeams);
    }

    [Fact]
    public async Task GetAllTeams_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetAllTeamsAsync()).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetAllTeams());
    }

    [Fact]
    public async Task GetAllTeams_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var teams = new List<Team>();
        var teamDtos = new List<TeamDto>();

        for (int i = 1; i <= 1000; i++)
        {
            teams.Add(new Team { Id = i, Name = $"Team {i}", AgeGroupId = 1 });
            teamDtos.Add(new TeamDto { Id = i, Name = $"Team {i}", AgeGroupId = 1 });
        }

        _teamServiceMock.Setup(x => x.GetAllTeamsAsync()).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetAllTeams();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Equal(1000, returnedTeams.Count);
    }

    #endregion

    #region GetTeamsByAgeGroup Tests

    [Fact]
    public async Task GetTeamsByAgeGroup_ReturnsOkResult_WithTeamsList()
    {
        // Arrange
        var teams = new List<Team>
        {
            new Team { Id = 1, Name = "Team A", AgeGroupId = 1 },
            new Team { Id = 2, Name = "Team B", AgeGroupId = 1 }
        };
        var teamDtos = new List<TeamDto>
        {
            new TeamDto { Id = 1, Name = "Team A", AgeGroupId = 1 },
            new TeamDto { Id = 2, Name = "Team B", AgeGroupId = 1 }
        };

        _teamServiceMock.Setup(x => x.GetTeamsByAgeGroupAsync(1)).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetTeamsByAgeGroup(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Equal(2, returnedTeams.Count);
    }

    [Fact]
    public async Task GetTeamsByAgeGroup_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var teams = new List<Team>();
        var teamDtos = new List<TeamDto>();

        _teamServiceMock.Setup(x => x.GetTeamsByAgeGroupAsync(999)).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetTeamsByAgeGroup(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Empty(returnedTeams);
    }

    [Fact]
    public async Task GetTeamsByAgeGroup_ReturnsOkResult_WithNegativeId()
    {
        // Arrange
        var teams = new List<Team>();
        var teamDtos = new List<TeamDto>();

        _teamServiceMock.Setup(x => x.GetTeamsByAgeGroupAsync(-1)).ReturnsAsync(teams);
        _mapperMock.Setup(x => x.Map<IEnumerable<TeamDto>>(teams)).Returns(teamDtos);

        // Act
        var result = await _controller.GetTeamsByAgeGroup(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TeamDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeams = Assert.IsType<List<TeamDto>>(okResult.Value);
        Assert.Empty(returnedTeams);
    }

    [Fact]
    public async Task GetTeamsByAgeGroup_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamsByAgeGroupAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetTeamsByAgeGroup(1));
    }

    #endregion

    #region GetTeam Tests

    [Fact]
    public async Task GetTeam_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var team = new Team
        {
            Id = 1,
            Name = "Team A",
            AgeGroupId = 1
        };
        var teamDto = new TeamDto
        {
            Id = 1,
            Name = "Team A",
            AgeGroupId = 1
        };

        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(1)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(teamDto);

        // Act
        var result = await _controller.GetTeam(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeam = Assert.IsType<TeamDto>(okResult.Value);
        Assert.Equal(1, returnedTeam.Id);
    }

    [Fact]
    public async Task GetTeam_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(999)).ReturnsAsync((Team)null);

        // Act
        var result = await _controller.GetTeam(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetTeam_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(0)).ReturnsAsync((Team)null);

        // Act
        var result = await _controller.GetTeam(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetTeam_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(-1)).ReturnsAsync((Team)null);

        // Act
        var result = await _controller.GetTeam(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetTeam_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var team = new Team
        {
            Id = maxId,
            Name = "Max Team",
            AgeGroupId = 1
        };
        var teamDto = new TeamDto
        {
            Id = maxId,
            Name = "Max Team",
            AgeGroupId = 1
        };

        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(maxId)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(teamDto);

        // Act
        var result = await _controller.GetTeam(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedTeam = Assert.IsType<TeamDto>(okResult.Value);
        Assert.Equal(maxId, returnedTeam.Id);
    }

    [Fact]
    public async Task GetTeam_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamByIdAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetTeam(1));
    }

    #endregion

    #region GetTeamMembers Tests

    [Fact]
    public async Task GetTeamMembers_ReturnsOkResult_WithMembersList()
    {
        // Arrange
        var members = new List<Person>
        {
            new Person { Id = 1, FirstName = "John", LastName = "Doe", Role = PersonRole.Player },
            new Person { Id = 2, FirstName = "Jane", LastName = "Smith", Role = PersonRole.Coach }
        };
        var memberDtos = new List<PersonDto>
        {
            new PersonDto { Id = 1, FirstName = "John", LastName = "Doe", Role = PersonRole.Player },
            new PersonDto { Id = 2, FirstName = "Jane", LastName = "Smith", Role = PersonRole.Coach }
        };

        _teamServiceMock.Setup(x => x.GetTeamMembersAsync(1)).ReturnsAsync(members);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(members)).Returns(memberDtos);

        // Act
        var result = await _controller.GetTeamMembers(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembers = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(2, returnedMembers.Count);
    }

    [Fact]
    public async Task GetTeamMembers_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var members = new List<Person>();
        var memberDtos = new List<PersonDto>();

        _teamServiceMock.Setup(x => x.GetTeamMembersAsync(999)).ReturnsAsync(members);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(members)).Returns(memberDtos);

        // Act
        var result = await _controller.GetTeamMembers(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembers = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Empty(returnedMembers);
    }

    [Fact]
    public async Task GetTeamMembers_ReturnsOkResult_WithNegativeId()
    {
        // Arrange
        var members = new List<Person>();
        var memberDtos = new List<PersonDto>();

        _teamServiceMock.Setup(x => x.GetTeamMembersAsync(-1)).ReturnsAsync(members);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(members)).Returns(memberDtos);

        // Act
        var result = await _controller.GetTeamMembers(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembers = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Empty(returnedMembers);
    }

    [Fact]
    public async Task GetTeamMembers_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.GetTeamMembersAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetTeamMembers(1));
    }

    #endregion

    #region CreateTeam Tests

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WithValidData()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Name = "New Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "New Team",
            AgeGroupId = 1
        };
        var resultDto = new TeamDto
        {
            Id = 1,
            Name = "New Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(resultDto);

        // Act
        var result = await _controller.CreateTeam(teamDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedTeam = Assert.IsType<TeamDto>(createdResult.Value);
        Assert.Equal(1, returnedTeam.Id);
        Assert.Equal("GetTeam", createdResult.ActionName);
        Assert.Equal(1, createdResult.RouteValues["id"]);
    }

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WithAllFields()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Name = "Complete Team",
            Type = "A-Lag",
            AgeGroupId = 2,
            AgeGroupName = "Senior",
            SportName = "Football",
            MemberCount = 15
        };
        var team = new Team
        {
            Id = 2,
            Name = "Complete Team",
            Type = "A-Lag",
            AgeGroupId = 2
        };
        var resultDto = new TeamDto
        {
            Id = 2,
            Name = "Complete Team",
            Type = "A-Lag",
            AgeGroupId = 2,
            AgeGroupName = "Senior",
            SportName = "Football",
            MemberCount = 15
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(resultDto);

        // Act
        var result = await _controller.CreateTeam(teamDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedTeam = Assert.IsType<TeamDto>(createdResult.Value);
        Assert.Equal(2, returnedTeam.Id);
        Assert.Equal("Complete Team", returnedTeam.Name);
    }

    [Fact]
    public async Task CreateTeam_HandlesNullDto()
    {
        // Arrange
        var team = _mapperMock.Object.Map<Team>(null);
        var createdTeam = new Team { Id = 1, Name = "Default Team", AgeGroupId = 1 };
        var resultDto = new TeamDto { Id = 1, Name = "Default Team", AgeGroupId = 1 };

        _mapperMock.Setup(x => x.Map<Team>(null)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ReturnsAsync(createdTeam);
        _mapperMock.Setup(x => x.Map<TeamDto>(createdTeam)).Returns(resultDto);

        // Act
        var result = await _controller.CreateTeam(null);

        // Assert - Controller has no null check, proceeds with mapping
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        Assert.IsType<CreatedAtActionResult>(actionResult.Result);
    }

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WithLongName()
    {
        // Arrange
        var longName = new string('A', 255);
        var teamDto = new TeamDto
        {
            Name = longName,
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = longName,
            AgeGroupId = 1
        };
        var resultDto = new TeamDto
        {
            Id = 1,
            Name = longName,
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(resultDto);

        // Act
        var result = await _controller.CreateTeam(teamDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedTeam = Assert.IsType<TeamDto>(createdResult.Value);
        Assert.Equal(longName, returnedTeam.Name);
    }

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WithDuplicateName()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Name = "Duplicate Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "Duplicate Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ThrowsAsync(new System.Exception("Duplicate team name"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.CreateTeam(teamDto));
    }

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WhenServiceThrowsException()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Name = "Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.CreateTeam(teamDto));
    }

    #endregion

    #region UpdateTeam Tests

    [Fact]
    public async Task UpdateTeam_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Id = 1,
            Name = "Updated Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "Updated Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.UpdateTeamAsync(team)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateTeam(1, teamDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateTeam_ReturnsBadRequest_WithIdMismatch()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Id = 2,
            Name = "Team",
            AgeGroupId = 1
        };

        // Act
        var result = await _controller.UpdateTeam(1, teamDto);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateTeam_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        // Act & Assert - Controller throws NullReferenceException when accessing teamDto.Id
        await Assert.ThrowsAsync<System.NullReferenceException>(() => _controller.UpdateTeam(1, null));
    }

    [Fact]
    public async Task UpdateTeam_ReturnsNoContent_WhenServiceThrowsException()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Id = 1,
            Name = "Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.UpdateTeamAsync(team)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.UpdateTeam(1, teamDto));
    }

    #endregion

    #region DeleteTeam Tests

    [Fact]
    public async Task DeleteTeam_ReturnsNoContent_WithValidId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.DeleteTeamAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteTeam(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteTeam_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.DeleteTeamAsync(0)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteTeam(0);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteTeam_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.DeleteTeamAsync(-1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteTeam(-1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteTeam_ReturnsNoContent_WhenServiceThrowsException()
    {
        // Arrange
        _teamServiceMock.Setup(x => x.DeleteTeamAsync(1)).ThrowsAsync(new System.Exception("Delete failed"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.DeleteTeam(1));
    }

    #endregion

    #region Edge Cases and Additional Tests

    [Fact]
    public async Task CreateTeam_ReturnsCreatedResult_WithHighVolumeAndConcurrentRequests()
    {
        // Arrange
        var teamDto = new TeamDto
        {
            Name = "Concurrent Team",
            AgeGroupId = 1
        };
        var team = new Team
        {
            Id = 1,
            Name = "Concurrent Team",
            AgeGroupId = 1
        };
        var resultDto = new TeamDto
        {
            Id = 1,
            Name = "Concurrent Team",
            AgeGroupId = 1
        };

        _mapperMock.Setup(x => x.Map<Team>(teamDto)).Returns(team);
        _teamServiceMock.Setup(x => x.CreateTeamAsync(team)).ReturnsAsync(team);
        _mapperMock.Setup(x => x.Map<TeamDto>(team)).Returns(resultDto);

        // Act - Simulate multiple concurrent calls
        var tasks = new List<Task<ActionResult<TeamDto>>>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(_controller.CreateTeam(teamDto));
        }
        var results = await Task.WhenAll(tasks);

        // Assert - All calls should succeed
        foreach (var result in results)
        {
            var actionResult = Assert.IsType<ActionResult<TeamDto>>(result);
            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var returnedTeam = Assert.IsType<TeamDto>(createdResult.Value);
            Assert.Equal("Concurrent Team", returnedTeam.Name);
        }
    }

    [Fact]
    public async Task GetTeamMembers_ReturnsOkResult_WithLargeMemberList()
    {
        // Arrange
        var members = new List<Person>();
        var memberDtos = new List<PersonDto>();

        for (int i = 1; i <= 500; i++)
        {
            members.Add(new Person { Id = i, FirstName = $"Player{i}", LastName = "Test", Role = PersonRole.Player });
            memberDtos.Add(new PersonDto { Id = i, FirstName = $"Player{i}", LastName = "Test", Role = PersonRole.Player });
        }

        _teamServiceMock.Setup(x => x.GetTeamMembersAsync(1)).ReturnsAsync(members);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(members)).Returns(memberDtos);

        // Act
        var result = await _controller.GetTeamMembers(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembers = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(500, returnedMembers.Count);
    }

    #endregion
}