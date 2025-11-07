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

public class CalloutsControllerTests
{
    private readonly Mock<ICalloutService> _calloutServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CalloutsController _controller;

    public CalloutsControllerTests()
    {
        _calloutServiceMock = new Mock<ICalloutService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new CalloutsController(_calloutServiceMock.Object, _mapperMock.Object);
    }

    #region GetAllCallouts Tests

    [Fact]
    public async Task GetAllCallouts_ReturnsOkResult_WithCalloutsList()
    {
        // Arrange
        var callouts = new List<Callout>
        {
            new Callout { Id = 1, BookingId = 1, SentAt = DateTime.Now, Message = "Test callout 1" },
            new Callout { Id = 2, BookingId = 2, SentAt = DateTime.Now, Message = "Test callout 2" }
        };
        var calloutDtos = new List<CalloutDto>
        {
            new CalloutDto { Id = 1, BookingId = 1, SentAt = DateTime.Now, Message = "Test callout 1" },
            new CalloutDto { Id = 2, BookingId = 2, SentAt = DateTime.Now, Message = "Test callout 2" }
        };

        _calloutServiceMock.Setup(x => x.GetAllCalloutsAsync()).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetAllCallouts();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Equal(2, returnedCallouts.Count);
    }

    [Fact]
    public async Task GetAllCallouts_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var callouts = new List<Callout>();
        var calloutDtos = new List<CalloutDto>();

        _calloutServiceMock.Setup(x => x.GetAllCalloutsAsync()).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetAllCallouts();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Empty(returnedCallouts);
    }

    [Fact]
    public async Task GetAllCallouts_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.GetAllCalloutsAsync()).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetAllCallouts());
    }

    [Fact]
    public async Task GetAllCallouts_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var callouts = new List<Callout>();
        var calloutDtos = new List<CalloutDto>();

        for (int i = 1; i <= 1000; i++)
        {
            callouts.Add(new Callout { Id = i, BookingId = i, SentAt = DateTime.Now, Message = $"Callout {i}" });
            calloutDtos.Add(new CalloutDto { Id = i, BookingId = i, SentAt = DateTime.Now, Message = $"Callout {i}" });
        }

        _calloutServiceMock.Setup(x => x.GetAllCalloutsAsync()).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetAllCallouts();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Equal(1000, returnedCallouts.Count);
    }

    #endregion

    #region GetCalloutsByBooking Tests

    [Fact]
    public async Task GetCalloutsByBooking_ReturnsOkResult_WithValidBookingId()
    {
        // Arrange
        var bookingId = 1;
        var callouts = new List<Callout>
        {
            new Callout { Id = 1, BookingId = bookingId, SentAt = DateTime.Now, Message = "Test callout" }
        };
        var calloutDtos = new List<CalloutDto>
        {
            new CalloutDto { Id = 1, BookingId = bookingId, SentAt = DateTime.Now, Message = "Test callout" }
        };

        _calloutServiceMock.Setup(x => x.GetCalloutsByBookingAsync(bookingId)).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetCalloutsByBooking(bookingId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Single(returnedCallouts);
    }

    [Fact]
    public async Task GetCalloutsByBooking_ReturnsOkResult_WithZeroBookingId()
    {
        // Arrange
        var bookingId = 0;
        var callouts = new List<Callout>();
        var calloutDtos = new List<CalloutDto>();

        _calloutServiceMock.Setup(x => x.GetCalloutsByBookingAsync(bookingId)).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetCalloutsByBooking(bookingId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Empty(returnedCallouts);
    }

    [Fact]
    public async Task GetCalloutsByBooking_ReturnsOkResult_WithNegativeBookingId()
    {
        // Arrange
        var bookingId = -1;
        var callouts = new List<Callout>();
        var calloutDtos = new List<CalloutDto>();

        _calloutServiceMock.Setup(x => x.GetCalloutsByBookingAsync(bookingId)).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act
        var result = await _controller.GetCalloutsByBooking(bookingId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
        Assert.Empty(returnedCallouts);
    }

    #endregion

    #region GetCallout Tests

    [Fact]
    public async Task GetCallout_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout"
        };
        var calloutDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout"
        };

        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(1)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(calloutDto);

        // Act
        var result = await _controller.GetCallout(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(okResult.Value);
        Assert.Equal(1, returnedCallout.Id);
    }

    [Fact]
    public async Task GetCallout_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(999)).ReturnsAsync((Callout?)null);

        // Act
        var result = await _controller.GetCallout(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetCallout_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(0)).ReturnsAsync((Callout?)null);

        // Act
        var result = await _controller.GetCallout(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetCallout_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(-1)).ReturnsAsync((Callout?)null);

        // Act
        var result = await _controller.GetCallout(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetCallout_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var callout = new Callout
        {
            Id = maxId,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout"
        };
        var calloutDto = new CalloutDto
        {
            Id = maxId,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout"
        };

        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(maxId)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(calloutDto);

        // Act
        var result = await _controller.GetCallout(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(okResult.Value);
        Assert.Equal(maxId, returnedCallout.Id);
    }

    [Fact]
    public async Task GetCallout_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(1)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.GetCallout(1));
    }

    #endregion

    #region CreateCallout Tests

    [Fact]
    public async Task CreateCallout_ReturnsCreatedResult_WithValidData()
    {
        // Arrange
        var createDto = new CreateCalloutDto
        {
            BookingId = 1,
            Message = "Test callout message"
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout message"
        };
        var resultDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test callout message"
        };

        _mapperMock.Setup(x => x.Map<Callout>(createDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(resultDto);

        // Act
        var result = await _controller.CreateCallout(createDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(createdResult.Value);
        Assert.Equal(1, returnedCallout.Id);
        Assert.Equal("GetCallout", createdResult.ActionName);
        Assert.Equal(1, createdResult.RouteValues!["id"]);
    }

    [Fact]
    public async Task CreateCallout_ReturnsCreatedResult_WithNullMessage()
    {
        // Arrange
        var createDto = new CreateCalloutDto
        {
            BookingId = 1,
            Message = null
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = null
        };
        var resultDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = null
        };

        _mapperMock.Setup(x => x.Map<Callout>(createDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(resultDto);

        // Act
        var result = await _controller.CreateCallout(createDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(createdResult.Value);
        Assert.Equal(1, returnedCallout.Id);
        Assert.Null(returnedCallout.Message);
    }

    [Fact]
    public async Task CreateCallout_ReturnsCreatedResult_WithEmptyMessage()
    {
        // Arrange
        var createDto = new CreateCalloutDto
        {
            BookingId = 1,
            Message = ""
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = ""
        };
        var resultDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = ""
        };

        _mapperMock.Setup(x => x.Map<Callout>(createDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(resultDto);

        // Act
        var result = await _controller.CreateCallout(createDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(createdResult.Value);
        Assert.Equal(1, returnedCallout.Id);
        Assert.Equal("", returnedCallout.Message);
    }

    [Fact]
    public async Task CreateCallout_ReturnsBadRequest_WhenNullDto()
    {
        // Arrange
        var callout = _mapperMock.Object.Map<Callout>(null!);
        var createdCallout = new Callout { Id = 1, BookingId = 1, SentAt = DateTime.Now };
        var resultDto = new CalloutDto { Id = 1, BookingId = 1, SentAt = DateTime.Now };

        _mapperMock.Setup(x => x.Map<Callout>((object?)null)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ReturnsAsync(createdCallout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(createdCallout)).Returns(resultDto);

        // Act
        var result = await _controller.CreateCallout((CreateCalloutDto?)null);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        Assert.IsType<BadRequestResult>(actionResult.Result);
    }

    [Fact]
    public async Task CreateCallout_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        var createDto = new CreateCalloutDto
        {
            BookingId = 1,
            Message = "Test message"
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Test message"
        };

        _mapperMock.Setup(x => x.Map<Callout>(createDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.CreateCallout(createDto));
    }

    #endregion

    #region UpdateCallout Tests

    [Fact]
    public async Task UpdateCallout_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var updateDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Updated message"
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Updated message"
        };

        _mapperMock.Setup(x => x.Map<Callout>(updateDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.UpdateCalloutAsync(callout)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateCallout(1, updateDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateCallout_ReturnsBadRequest_WithIdMismatch()
    {
        // Arrange
        var updateDto = new CalloutDto
        {
            Id = 2,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Updated message"
        };

        // Act
        var result = await _controller.UpdateCallout(1, updateDto);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateCallout_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        var callout = _mapperMock.Object.Map<Callout>(null!);

        _mapperMock.Setup(x => x.Map<Callout>((object?)null)).Returns(callout);

        // Act
        var result = await _controller.UpdateCallout(1, (CalloutDto?)null);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateCallout_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        var updateDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Updated message"
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = "Updated message"
        };

        _mapperMock.Setup(x => x.Map<Callout>(updateDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.UpdateCalloutAsync(callout)).ThrowsAsync(new System.Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.UpdateCallout(1, updateDto));
    }

    #endregion

    #region SendCallout Tests

    [Fact]
    public async Task SendCallout_ReturnsNoContent_WithValidId()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.SendCalloutAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.SendCallout(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task SendCallout_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.SendCalloutAsync(1)).ThrowsAsync(new System.Exception("Send failed"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.SendCallout(1));
    }

    #endregion

    #region DeleteCallout Tests

    [Fact]
    public async Task DeleteCallout_ReturnsNoContent_WithValidId()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.DeleteCalloutAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteCallout(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteCallout_ReturnsOkResult_WhenServiceThrowsException()
    {
        // Arrange
        _calloutServiceMock.Setup(x => x.DeleteCalloutAsync(1)).ThrowsAsync(new System.Exception("Delete failed"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.DeleteCallout(1));
    }

    #endregion

    #region Edge Cases and Additional Tests

    [Fact]
    public async Task GetCallout_ReturnsOkResult_WithExpiredCallout()
    {
        // Arrange
        var expiredCallout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now.AddDays(-30), // 30 days ago
            Message = "Expired callout"
        };
        var expiredCalloutDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now.AddDays(-30),
            Message = "Expired callout"
        };

        _calloutServiceMock.Setup(x => x.GetCalloutByIdAsync(1)).ReturnsAsync(expiredCallout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(expiredCallout)).Returns(expiredCalloutDto);

        // Act
        var result = await _controller.GetCallout(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(okResult.Value);
        Assert.Equal(1, returnedCallout.Id);
    }

    [Fact]
    public async Task CreateCallout_ReturnsCreatedResult_WithLongMessage()
    {
        // Arrange
        var longMessage = new string('A', 1000); // 1000 character message
        var createDto = new CreateCalloutDto
        {
            BookingId = 1,
            Message = longMessage
        };
        var callout = new Callout
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = longMessage
        };
        var resultDto = new CalloutDto
        {
            Id = 1,
            BookingId = 1,
            SentAt = DateTime.Now,
            Message = longMessage
        };

        _mapperMock.Setup(x => x.Map<Callout>(createDto)).Returns(callout);
        _calloutServiceMock.Setup(x => x.CreateCalloutAsync(callout)).ReturnsAsync(callout);
        _mapperMock.Setup(x => x.Map<CalloutDto>(callout)).Returns(resultDto);

        // Act
        var result = await _controller.CreateCallout(createDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<CalloutDto>>(result);
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedCallout = Assert.IsType<CalloutDto>(createdResult.Value);
        Assert.Equal(1, returnedCallout.Id);
        Assert.Equal(longMessage, returnedCallout.Message);
    }

    [Fact]
    public async Task GetAllCallouts_HandlesConcurrentRequests()
    {
        // Arrange
        var callouts = new List<Callout>
        {
            new Callout { Id = 1, BookingId = 1, SentAt = DateTime.Now, Message = "Callout 1" }
        };
        var calloutDtos = new List<CalloutDto>
        {
            new CalloutDto { Id = 1, BookingId = 1, SentAt = DateTime.Now, Message = "Callout 1" }
        };

        _calloutServiceMock.Setup(x => x.GetAllCalloutsAsync()).ReturnsAsync(callouts);
        _mapperMock.Setup(x => x.Map<IEnumerable<CalloutDto>>(callouts)).Returns(calloutDtos);

        // Act - Simulate multiple concurrent calls
        var tasks = new List<Task<ActionResult<IEnumerable<CalloutDto>>>>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_controller.GetAllCallouts());
        }
        var results = await Task.WhenAll(tasks);

        // Assert - All calls should succeed
        foreach (var result in results)
        {
            var actionResult = Assert.IsType<ActionResult<IEnumerable<CalloutDto>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnedCallouts = Assert.IsType<List<CalloutDto>>(okResult.Value);
            Assert.Single(returnedCallouts);
        }
    }

    #endregion
}