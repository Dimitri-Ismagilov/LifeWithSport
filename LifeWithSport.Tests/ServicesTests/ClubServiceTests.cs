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

public class ClubServiceTests
{
    private readonly Mock<IRepository<Club>> _clubRepositoryMock;
    private readonly ClubService _clubService;
    private readonly List<Club> _testClubs;

    public ClubServiceTests()
    {
        _clubRepositoryMock = new Mock<IRepository<Club>>();
        _clubService = new ClubService(_clubRepositoryMock.Object);
        _testClubs = TestDataFactory.GetClubs();
    }

    [Fact]
    public async Task GetAllClubsAsync_ExistingClubs_ReturnsAllClubs()
    {
        // Arrange
        _clubRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testClubs);

        // Act
        var result = await _clubService.GetAllClubsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Equal("Göteborgs IF", result.First().Name);
        _clubRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllClubsAsync_NoClubs_ReturnsEmptyList()
    {
        // Arrange
        _clubRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Club>());

        // Act
        var result = await _clubService.GetAllClubsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _clubRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetClubByIdAsync_ExistingClub_ReturnsClub()
    {
        // Arrange
        var testClub = _testClubs.First();
        _clubRepositoryMock.Setup(x => x.GetByIdAsync(testClub.Id)).ReturnsAsync(testClub);

        // Act
        var result = await _clubService.GetClubByIdAsync(testClub.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testClub.Id, result.Id);
        Assert.Equal(testClub.Name, result.Name);
        _clubRepositoryMock.Verify(x => x.GetByIdAsync(testClub.Id), Times.Once);
    }

    [Fact]
    public async Task GetClubByIdAsync_NonExistingClub_ReturnsNull()
    {
        // Arrange
        _clubRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Club)null);

        // Act
        var result = await _clubService.GetClubByIdAsync(999);

        // Assert
        Assert.Null(result);
        _clubRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetClubByIdAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        _clubRepositoryMock.Setup(x => x.GetByIdAsync(-1)).ReturnsAsync((Club)null);

        // Act
        var result = await _clubService.GetClubByIdAsync(-1);

        // Assert
        Assert.Null(result);
        _clubRepositoryMock.Verify(x => x.GetByIdAsync(-1), Times.Once);
    }

    [Fact]
    public async Task CreateClubAsync_ValidClub_ReturnsCreatedClub()
    {
        // Arrange
        var newClub = new Club
        {
            Name = "Malmö FF",
            Address = "Eleda Stadion, Malmö",
            ContactEmail = "info@mff.se",
            PhoneNumber = "040-123456"
        };
        _clubRepositoryMock.Setup(x => x.AddAsync(newClub)).Returns(Task.CompletedTask);
        _clubRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _clubService.CreateClubAsync(newClub);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Malmö FF", result.Name);
        Assert.Equal("Eleda Stadion, Malmö", result.Address);
        _clubRepositoryMock.Verify(x => x.AddAsync(newClub), Times.Once);
        _clubRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateClubAsync_NullClub_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _clubService.CreateClubAsync(null));
    }

    [Fact]
    public async Task CreateClubAsync_ClubWithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var invalidClub = new Club { Name = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _clubService.CreateClubAsync(invalidClub));
    }

    [Fact]
    public async Task CreateClubAsync_ClubWithNullName_ThrowsArgumentException()
    {
        // Arrange
        var invalidClub = new Club { Name = null };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _clubService.CreateClubAsync(invalidClub));
    }

    [Fact]
    public async Task UpdateClubAsync_ValidClub_UpdatesSuccessfully()
    {
        // Arrange
        var existingClub = _testClubs.First();
        var updatedClub = new Club
        {
            Id = existingClub.Id,
            Name = "Updated Göteborgs IF",
            Address = existingClub.Address,
            ContactEmail = existingClub.ContactEmail,
            PhoneNumber = existingClub.PhoneNumber
        };
        _clubRepositoryMock.Setup(x => x.UpdateAsync(updatedClub)).Returns(Task.CompletedTask);
        _clubRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _clubService.UpdateClubAsync(updatedClub);

        // Assert
        _clubRepositoryMock.Verify(x => x.UpdateAsync(updatedClub), Times.Once);
        _clubRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateClubAsync_NullClub_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _clubService.UpdateClubAsync(null));
    }

    [Fact]
    public async Task DeleteClubAsync_ExistingClub_DeletesSuccessfully()
    {
        // Arrange
        var clubId = 1;
        _clubRepositoryMock.Setup(x => x.DeleteAsync(clubId)).Returns(Task.CompletedTask);
        _clubRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _clubService.DeleteClubAsync(clubId);

        // Assert
        _clubRepositoryMock.Verify(x => x.DeleteAsync(clubId), Times.Once);
        _clubRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteClubAsync_NonExistingClub_StillCallsDelete()
    {
        // Arrange
        var clubId = 999;
        _clubRepositoryMock.Setup(x => x.DeleteAsync(clubId)).Returns(Task.CompletedTask);
        _clubRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _clubService.DeleteClubAsync(clubId);

        // Assert
        _clubRepositoryMock.Verify(x => x.DeleteAsync(clubId), Times.Once);
        _clubRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteClubAsync_InvalidId_StillCallsDelete()
    {
        // Arrange
        var clubId = -1;
        _clubRepositoryMock.Setup(x => x.DeleteAsync(clubId)).Returns(Task.CompletedTask);
        _clubRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _clubService.DeleteClubAsync(clubId);

        // Assert
        _clubRepositoryMock.Verify(x => x.DeleteAsync(clubId), Times.Once);
        _clubRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}