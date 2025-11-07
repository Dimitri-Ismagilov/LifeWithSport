using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Xunit;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;
using LifeWithSport.Infrastructure.Services;
using LifeWithSport.Tests.TestData;

namespace LifeWithSport.Tests;

public class TeamServiceTests
{
    private readonly Mock<IRepository<Team>> _teamRepositoryMock;
    private readonly Mock<IRepository<PersonTeam>> _personTeamRepositoryMock;
    private readonly TeamService _teamService;
    private readonly List<Team> _testTeams;
    private readonly List<PersonTeam> _testPersonTeams;

    public TeamServiceTests()
    {
        _teamRepositoryMock = new Mock<IRepository<Team>>();
        _personTeamRepositoryMock = new Mock<IRepository<PersonTeam>>();
        _teamService = new TeamService(_teamRepositoryMock.Object, _personTeamRepositoryMock.Object);
        _testTeams = TestDataFactory.GetTeams();
        _testPersonTeams = TestDataFactory.GetPersonTeams();
    }

    [Fact]
    public async Task GetAllTeamsAsync_ExistingTeams_ReturnsAllTeams()
    {
        // Arrange
        _teamRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testTeams);

        // Act
        var result = await _teamService.GetAllTeamsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _teamRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTeamByIdAsync_ExistingTeam_ReturnsTeam()
    {
        // Arrange
        var testTeam = _testTeams.First();
        _teamRepositoryMock.Setup(x => x.GetByIdAsync(testTeam.Id)).ReturnsAsync(testTeam);

        // Act
        var result = await _teamService.GetTeamByIdAsync(testTeam.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testTeam.Id, result.Id);
        Assert.Equal(testTeam.Name, result.Name);
        _teamRepositoryMock.Verify(x => x.GetByIdAsync(testTeam.Id), Times.Once);
    }

    [Fact]
    public async Task GetTeamByIdAsync_NonExistingTeam_ReturnsNull()
    {
        // Arrange
        _teamRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Team)null);

        // Act
        var result = await _teamService.GetTeamByIdAsync(999);

        // Assert
        Assert.Null(result);
        _teamRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetTeamsByAgeGroupAsync_ExistingAgeGroup_ReturnsTeams()
    {
        // Arrange
        var ageGroupId = 1;
        var expectedTeams = _testTeams.Where(t => t.AgeGroupId == ageGroupId);
        _teamRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testTeams);

        // Act
        var result = await _teamService.GetTeamsByAgeGroupAsync(ageGroupId);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("GIF P19-01", result.First().Name);
        _teamRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTeamsByAgeGroupAsync_NonExistingAgeGroup_ReturnsEmptyList()
    {
        // Arrange
        var ageGroupId = 999;
        _teamRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testTeams);

        // Act
        var result = await _teamService.GetTeamsByAgeGroupAsync(ageGroupId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _teamRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTeamMembersAsync_ExistingTeam_ReturnsTeamMembers()
    {
        // Arrange
        var teamId = 1;
        var teamMembers = _testPersonTeams.Where(pt => pt.TeamId == teamId).Select(pt => pt.Person).ToList();
        _personTeamRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersonTeams);

        // Act
        var result = await _teamService.GetTeamMembersAsync(teamId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count()); // Erik and Lars
        Assert.Contains(result, p => p.FirstName == "Erik");
        Assert.Contains(result, p => p.FirstName == "Lars");
        _personTeamRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTeamMembersAsync_TeamWithNoMembers_ReturnsEmptyList()
    {
        // Arrange
        var teamId = 999; // Non-existing team
        _personTeamRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersonTeams);

        // Act
        var result = await _teamService.GetTeamMembersAsync(teamId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _personTeamRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTeamAsync_ValidTeam_ReturnsCreatedTeam()
    {
        // Arrange
        var newTeam = new Team
        {
            Name = "GIF P18-01",
            Type = "A-Lag",
            AgeGroupId = 1
        };
        _teamRepositoryMock.Setup(x => x.AddAsync(newTeam)).Returns(Task.CompletedTask);
        _teamRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _teamService.CreateTeamAsync(newTeam);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("GIF P18-01", result.Name);
        Assert.Equal("A-Lag", result.Type);
        _teamRepositoryMock.Verify(x => x.AddAsync(newTeam), Times.Once);
        _teamRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTeamAsync_NullTeam_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _teamService.CreateTeamAsync(null));
    }

    [Fact]
    public async Task CreateTeamAsync_TeamWithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var invalidTeam = new Team { Name = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _teamService.CreateTeamAsync(invalidTeam));
    }

    [Fact]
    public async Task CreateTeamAsync_TeamWithNullName_ThrowsArgumentException()
    {
        // Arrange
        var invalidTeam = new Team { Name = null };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _teamService.CreateTeamAsync(invalidTeam));
    }

    [Fact]
    public async Task UpdateTeamAsync_ValidTeam_UpdatesSuccessfully()
    {
        // Arrange
        var existingTeam = _testTeams.First();
        var updatedTeam = new Team
        {
            Id = existingTeam.Id,
            Name = "Updated GIF P19-01",
            Type = existingTeam.Type,
            AgeGroupId = existingTeam.AgeGroupId
        };
        _teamRepositoryMock.Setup(x => x.UpdateAsync(updatedTeam)).Returns(Task.CompletedTask);
        _teamRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _teamService.UpdateTeamAsync(updatedTeam);

        // Assert
        _teamRepositoryMock.Verify(x => x.UpdateAsync(updatedTeam), Times.Once);
        _teamRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateTeamAsync_NullTeam_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _teamService.UpdateTeamAsync(null));
    }

    [Fact]
    public async Task DeleteTeamAsync_ExistingTeam_DeletesSuccessfully()
    {
        // Arrange
        var teamId = 1;
        _teamRepositoryMock.Setup(x => x.DeleteAsync(teamId)).Returns(Task.CompletedTask);
        _teamRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _teamService.DeleteTeamAsync(teamId);

        // Assert
        _teamRepositoryMock.Verify(x => x.DeleteAsync(teamId), Times.Once);
        _teamRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}