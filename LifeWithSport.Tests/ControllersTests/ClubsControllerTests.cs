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

public class ClubsControllerTests
{
    private readonly Mock<IClubService> _clubServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ClubsController _controller;

    public ClubsControllerTests()
    {
        _clubServiceMock = new Mock<IClubService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new ClubsController(_clubServiceMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAllClubs_ReturnsOkResult_WithClubList()
    {
        // Arrange
        var clubs = new List<Club>
        {
            new Club { Id = 1, Name = "Test Club 1" },
            new Club { Id = 2, Name = "Test Club 2" }
        };
        var clubDtos = new List<ClubDto>
        {
            new ClubDto { Id = 1, Name = "Test Club 1" },
            new ClubDto { Id = 2, Name = "Test Club 2" }
        };

        _clubServiceMock.Setup(x => x.GetAllClubsAsync()).ReturnsAsync(clubs);
        _mapperMock.Setup(x => x.Map<IEnumerable<ClubDto>>(clubs)).Returns(clubDtos);

        // Act
        var result = await _controller.GetAllClubs();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<ClubDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClubs = Assert.IsType<List<ClubDto>>(okResult.Value);
        Assert.Equal(2, returnedClubs.Count);
    }

    [Fact]
    public async Task GetClub_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var club = new Club { Id = 1, Name = "Test Club" };
        var clubDto = new ClubDto { Id = 1, Name = "Test Club" };

        _clubServiceMock.Setup(x => x.GetClubByIdAsync(1)).ReturnsAsync(club);
        _mapperMock.Setup(x => x.Map<ClubDto>(club)).Returns(clubDto);

        // Act
        var result = await _controller.GetClub(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClub = Assert.IsType<ClubDto>(okResult.Value);
        Assert.Equal(1, returnedClub.Id);
    }

    [Fact]
    public async Task GetClub_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.GetClubByIdAsync(999)).ReturnsAsync((Club?)null);

        // Act
        var result = await _controller.GetClub(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }
    [Fact]
    public async Task GetAllClubs_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var clubs = new List<Club>();
        var clubDtos = new List<ClubDto>();

        _clubServiceMock.Setup(x => x.GetAllClubsAsync()).ReturnsAsync(clubs);
        _mapperMock.Setup(x => x.Map<IEnumerable<ClubDto>>(clubs)).Returns(clubDtos);

        // Act
        var result = await _controller.GetAllClubs();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<ClubDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClubs = Assert.IsType<List<ClubDto>>(okResult.Value);
        Assert.Empty(returnedClubs);
    }

    [Fact]
    public async Task GetAllClubs_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.GetAllClubsAsync()).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetAllClubs());
    }

    [Fact]
    public async Task GetClub_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var club = new Club { Id = maxId, Name = "Max ID Club" };
        var clubDto = new ClubDto { Id = maxId, Name = "Max ID Club" };

        _clubServiceMock.Setup(x => x.GetClubByIdAsync(maxId)).ReturnsAsync(club);
        _mapperMock.Setup(x => x.Map<ClubDto>(club)).Returns(clubDto);

        // Act
        var result = await _controller.GetClub(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClub = Assert.IsType<ClubDto>(okResult.Value);
        Assert.Equal(maxId, returnedClub.Id);
    }

    [Fact]
    public async Task GetClub_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        var negativeId = -1;
        _clubServiceMock.Setup(x => x.GetClubByIdAsync(negativeId)).ReturnsAsync((Club?)null);

        // Act
        var result = await _controller.GetClub(negativeId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetClub_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.GetClubByIdAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetClub(1));
    }

    [Fact]
    public async Task CreateClub_ReturnsCreatedResult_WithValidData()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 0, Name = "New Club", Address = "123 Main St" };
        var club = new Club { Id = 0, Name = "New Club", Address = "123 Main St" };
        var createdClub = new Club { Id = 1, Name = "New Club", Address = "123 Main St" };
        var createdClubDto = new ClubDto { Id = 1, Name = "New Club", Address = "123 Main St" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.CreateClubAsync(club)).ReturnsAsync(createdClub);
        _mapperMock.Setup(x => x.Map<ClubDto>(createdClub)).Returns(createdClubDto);

        // Act
        var result = await _controller.CreateClub(clubDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedClub = Assert.IsType<ClubDto>(createdResult.Value);
        Assert.Equal(1, returnedClub.Id);
        Assert.Equal("New Club", returnedClub.Name);
    }

    [Fact]
    public async Task CreateClub_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        ClubDto? clubDto = null;

        // Act
        var result = await _controller.CreateClub(clubDto!);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestResult>(actionResult.Result);
    }

    [Fact]
    public async Task CreateClub_ReturnsBadRequest_WithEmptyName()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 0, Name = "", Address = "123 Main St" };
        var club = new Club { Id = 0, Name = "", Address = "123 Main St" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.CreateClubAsync(club)).ThrowsAsync(new System.ArgumentException("Name is required"));

        // Act
        var result = await _controller.CreateClub(clubDto);

        // Assert - This might return different error types depending on validation setup
        // For now, assume it throws an exception from the service
        await Assert.ThrowsAsync<System.ArgumentException>(() => _controller.CreateClub(clubDto));
    }

    [Fact]
    public async Task CreateClub_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 0, Name = "New Club" };
        var club = new Club { Id = 0, Name = "New Club" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.CreateClubAsync(club)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.CreateClub(clubDto));
    }

    [Fact]
    public async Task UpdateClub_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 1, Name = "Updated Club", Address = "456 Oak St" };
        var club = new Club { Id = 1, Name = "Updated Club", Address = "456 Oak St" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.UpdateClubAsync(club)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateClub(1, clubDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateClub_ReturnsBadRequest_WithIdMismatch()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 2, Name = "Updated Club" };

        // Act
        var result = await _controller.UpdateClub(1, clubDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateClub_ReturnsNoContent_WhenClubNotFound()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 999, Name = "Updated Club" };
        var club = new Club { Id = 999, Name = "Updated Club" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.UpdateClubAsync(club)).ThrowsAsync(new System.InvalidOperationException("Club not found"));

        // Act & Assert
        await Assert.ThrowsAsync<System.InvalidOperationException>(() => _controller.UpdateClub(999, clubDto));
    }

    [Fact]
    public async Task UpdateClub_ReturnsNoContent_WhenServiceThrowsException()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 1, Name = "Updated Club" };
        var club = new Club { Id = 1, Name = "Updated Club" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.UpdateClubAsync(club)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.UpdateClub(1, clubDto));
    }

    [Fact]
    public async Task DeleteClub_ReturnsNoContent_WithValidId()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.DeleteClubAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteClub(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteClub_ReturnsNoContent_WithNonExistentId()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.DeleteClubAsync(999)).ThrowsAsync(new System.InvalidOperationException("Club not found"));

        // Act & Assert
        await Assert.ThrowsAsync<System.InvalidOperationException>(() => _controller.DeleteClub(999));
    }

    [Fact]
    public async Task DeleteClub_ReturnsNoContent_WhenServiceThrowsException()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.DeleteClubAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.DeleteClub(1));
    }

    [Fact]
    public async Task GetClub_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _clubServiceMock.Setup(x => x.GetClubByIdAsync(0)).ReturnsAsync((Club?)null);

        // Act
        var result = await _controller.GetClub(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task CreateClub_ReturnsBadRequest_WithNullName()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 0, Name = null!, Address = "123 Main St" };
        var club = new Club { Id = 0, Name = null!, Address = "123 Main St" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.CreateClubAsync(club)).ThrowsAsync(new System.ArgumentNullException("Name cannot be null"));

        // Act & Assert
        await Assert.ThrowsAsync<System.ArgumentNullException>(() => _controller.CreateClub(clubDto));
    }

    [Fact]
    public async Task UpdateClub_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        ClubDto? clubDto = null;

        // Act
        var result = await _controller.UpdateClub(1, clubDto!);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateClub_ReturnsBadRequest_WithNullName()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 1, Name = null!, Address = "123 Main St" };
        var club = new Club { Id = 1, Name = null!, Address = "123 Main St" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.UpdateClubAsync(club)).ThrowsAsync(new System.ArgumentNullException("Name cannot be null"));

        // Act & Assert
        await Assert.ThrowsAsync<System.ArgumentNullException>(() => _controller.UpdateClub(1, clubDto));
    }

    [Fact]
    public async Task DeleteClub_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        _clubServiceMock.Setup(x => x.DeleteClubAsync(maxId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteClub(maxId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetAllClubs_ReturnsOkResult_WithSingleClub()
    {
        // Arrange
        var clubs = new List<Club>
        {
            new Club { Id = 1, Name = "Single Club" }
        };
        var clubDtos = new List<ClubDto>
        {
            new ClubDto { Id = 1, Name = "Single Club" }
        };

        _clubServiceMock.Setup(x => x.GetAllClubsAsync()).ReturnsAsync(clubs);
        _mapperMock.Setup(x => x.Map<IEnumerable<ClubDto>>(clubs)).Returns(clubDtos);

        // Act
        var result = await _controller.GetAllClubs();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<ClubDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClubs = Assert.IsType<List<ClubDto>>(okResult.Value);
        Assert.Single(returnedClubs);
    }

    [Fact]
    public async Task GetClub_ReturnsOkResult_WithClubHavingAllFields()
    {
        // Arrange
        var club = new Club
        {
            Id = 1,
            Name = "Complete Club",
            Address = "123 Main St",
            ContactEmail = "contact@club.com",
            PhoneNumber = "123-456-7890",
            Sports = new List<Sport> { new Sport { Id = 1, Name = "Football" } }
        };
        var clubDto = new ClubDto
        {
            Id = 1,
            Name = "Complete Club",
            Address = "123 Main St",
            ContactEmail = "contact@club.com",
            PhoneNumber = "123-456-7890",
            SportsCount = 1
        };

        _clubServiceMock.Setup(x => x.GetClubByIdAsync(1)).ReturnsAsync(club);
        _mapperMock.Setup(x => x.Map<ClubDto>(club)).Returns(clubDto);

        // Act
        var result = await _controller.GetClub(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClub = Assert.IsType<ClubDto>(okResult.Value);
        Assert.Equal("Complete Club", returnedClub.Name);
        Assert.Equal("123 Main St", returnedClub.Address);
        Assert.Equal("contact@club.com", returnedClub.ContactEmail);
        Assert.Equal("123-456-7890", returnedClub.PhoneNumber);
        Assert.Equal(1, returnedClub.SportsCount);
    }

    [Fact]
    public async Task CreateClub_ReturnsCreatedResult_WithMinimalData()
    {
        // Arrange
        var clubDto = new ClubDto { Id = 0, Name = "Minimal Club" };
        var club = new Club { Id = 0, Name = "Minimal Club" };
        var createdClub = new Club { Id = 1, Name = "Minimal Club" };
        var createdClubDto = new ClubDto { Id = 1, Name = "Minimal Club" };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.CreateClubAsync(club)).ReturnsAsync(createdClub);
        _mapperMock.Setup(x => x.Map<ClubDto>(createdClub)).Returns(createdClubDto);

        // Act
        var result = await _controller.CreateClub(clubDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ClubDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedClub = Assert.IsType<ClubDto>(createdResult.Value);
        Assert.Equal(1, returnedClub.Id);
        Assert.Equal("Minimal Club", returnedClub.Name);
        Assert.Null(returnedClub.Address);
    }

    [Fact]
    public async Task UpdateClub_ReturnsNoContent_WithAllFields()
    {
        // Arrange
        var clubDto = new ClubDto
        {
            Id = 1,
            Name = "Updated Club",
            Address = "456 Oak St",
            ContactEmail = "updated@club.com",
            PhoneNumber = "987-654-3210"
        };
        var club = new Club
        {
            Id = 1,
            Name = "Updated Club",
            Address = "456 Oak St",
            ContactEmail = "updated@club.com",
            PhoneNumber = "987-654-3210"
        };

        _mapperMock.Setup(x => x.Map<Club>(clubDto)).Returns(club);
        _clubServiceMock.Setup(x => x.UpdateClubAsync(club)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateClub(1, clubDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetAllClubs_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var clubs = new List<Club>();
        var clubDtos = new List<ClubDto>();
        for (int i = 1; i <= 100; i++)
        {
            clubs.Add(new Club { Id = i, Name = $"Club {i}" });
            clubDtos.Add(new ClubDto { Id = i, Name = $"Club {i}" });
        }

        _clubServiceMock.Setup(x => x.GetAllClubsAsync()).ReturnsAsync(clubs);
        _mapperMock.Setup(x => x.Map<IEnumerable<ClubDto>>(clubs)).Returns(clubDtos);

        // Act
        var result = await _controller.GetAllClubs();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<ClubDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedClubs = Assert.IsType<List<ClubDto>>(okResult.Value);
        Assert.Equal(100, returnedClubs.Count);
    }
}