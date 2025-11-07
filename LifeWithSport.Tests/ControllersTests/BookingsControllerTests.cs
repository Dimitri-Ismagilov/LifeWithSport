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

public class BookingsControllerTests
{
    private readonly Mock<IBookingService> _bookingServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly BookingsController _controller;

    public BookingsControllerTests()
    {
        _bookingServiceMock = new Mock<IBookingService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new BookingsController(_bookingServiceMock.Object, _mapperMock.Object);
    }

    #region GetAllBookings Tests

    [Fact]
    public async Task GetAllBookings_ReturnsOkResult_WithBookingsList()
    {
        // Arrange
        var bookings = new List<Booking>
        {
            new Booking
            {
                Id = 1,
                FacilityId = 1,
                TeamId = 1,
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                CreatedById = 1
            },
            new Booking
            {
                Id = 2,
                FacilityId = 2,
                TeamId = 2,
                StartTime = DateTime.Now.AddHours(3),
                EndTime = DateTime.Now.AddHours(4),
                CreatedById = 2
            }
        };
        var bookingDtos = new List<BookingDto>
        {
            new BookingDto
            {
                Id = 1,
                FacilityId = 1,
                TeamId = 1,
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                CreatedById = 1
            },
            new BookingDto
            {
                Id = 2,
                FacilityId = 2,
                TeamId = 2,
                StartTime = DateTime.Now.AddHours(3),
                EndTime = DateTime.Now.AddHours(4),
                CreatedById = 2
            }
        };

        _bookingServiceMock.Setup(x => x.GetAllBookingsAsync()).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetAllBookings();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Equal(2, returnedBookings.Count);
    }

    [Fact]
    public async Task GetAllBookings_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetAllBookingsAsync()).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetAllBookings();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetAllBookings_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var bookings = new List<Booking>();
        for (int i = 1; i <= 1000; i++)
        {
            bookings.Add(new Booking
            {
                Id = i,
                FacilityId = 1,
                TeamId = 1,
                StartTime = DateTime.Now.AddHours(i),
                EndTime = DateTime.Now.AddHours(i + 1),
                CreatedById = 1
            });
        }
        var bookingDtos = new List<BookingDto>();
        for (int i = 1; i <= 1000; i++)
        {
            bookingDtos.Add(new BookingDto
            {
                Id = i,
                FacilityId = 1,
                TeamId = 1,
                StartTime = DateTime.Now.AddHours(i),
                EndTime = DateTime.Now.AddHours(i + 1),
                CreatedById = 1
            });
        }

        _bookingServiceMock.Setup(x => x.GetAllBookingsAsync()).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetAllBookings();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Equal(1000, returnedBookings.Count);
    }

    [Fact]
    public async Task GetAllBookings_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _bookingServiceMock.Setup(x => x.GetAllBookingsAsync()).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAllBookings();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task GetAllBookings_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var bookings = new List<Booking>
        {
            new Booking { Id = 1, FacilityId = 1, TeamId = 1, StartTime = DateTime.Now, EndTime = DateTime.Now.AddHours(1), CreatedById = 1 }
        };

        _bookingServiceMock.Setup(x => x.GetAllBookingsAsync()).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.GetAllBookings();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region GetBookingsByFacility Tests

    [Fact]
    public async Task GetBookingsByFacility_ReturnsOkResult_WithValidParameters()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Now;
        var to = DateTime.Now.AddDays(7);
        var bookings = new List<Booking>
        {
            new Booking
            {
                Id = 1,
                FacilityId = facilityId,
                TeamId = 1,
                StartTime = from.AddHours(1),
                EndTime = from.AddHours(2),
                CreatedById = 1
            }
        };
        var bookingDtos = new List<BookingDto>
        {
            new BookingDto
            {
                Id = 1,
                FacilityId = facilityId,
                TeamId = 1,
                StartTime = from.AddHours(1),
                EndTime = from.AddHours(2),
                CreatedById = 1
            }
        };

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByFacility(facilityId, from, to);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Single(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByFacility_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Now;
        var to = DateTime.Now.AddDays(7);
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByFacility(facilityId, from, to);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByFacility_ReturnsOkResult_WithPastDateRange()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Now.AddDays(-7);
        var to = DateTime.Now.AddDays(-1);
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByFacility(facilityId, from, to);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByFacility_ReturnsOkResult_WithFutureDateRange()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Now.AddDays(30);
        var to = DateTime.Now.AddDays(37);
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByFacility(facilityId, from, to);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByFacility_ReturnsOkResult_WithExtremeDateRange()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.MinValue;
        var to = DateTime.MaxValue;
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByFacility(facilityId, from, to);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByFacility_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Now;
        var to = DateTime.Now.AddDays(7);

        _bookingServiceMock.Setup(x => x.GetBookingsByFacilityAsync(facilityId, from, to))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetBookingsByFacility(facilityId, from, to));
    }

    #endregion

    #region GetBookingsByTeam Tests

    [Fact]
    public async Task GetBookingsByTeam_ReturnsOkResult_WithValidTeamId()
    {
        // Arrange
        var teamId = 1;
        var bookings = new List<Booking>
        {
            new Booking
            {
                Id = 1,
                FacilityId = 1,
                TeamId = teamId,
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                CreatedById = 1
            }
        };
        var bookingDtos = new List<BookingDto>
        {
            new BookingDto
            {
                Id = 1,
                FacilityId = 1,
                TeamId = teamId,
                StartTime = DateTime.Now.AddHours(1),
                EndTime = DateTime.Now.AddHours(2),
                CreatedById = 1
            }
        };

        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByTeam(teamId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Single(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByTeam_ReturnsOkResult_WithZeroTeamId()
    {
        // Arrange
        var teamId = 0;
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByTeam(teamId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByTeam_ReturnsOkResult_WithNegativeTeamId()
    {
        // Arrange
        var teamId = -1;
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByTeam(teamId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByTeam_ReturnsOkResult_WithMaxIntTeamId()
    {
        // Arrange
        var teamId = int.MaxValue;
        var bookings = new List<Booking>();
        var bookingDtos = new List<BookingDto>();

        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByTeam(teamId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Empty(returnedBookings);
    }

    [Fact]
    public async Task GetBookingsByTeam_ReturnsOkResult_WithDuplicateBookings()
    {
        // Arrange
        var teamId = 1;
        var bookings = new List<Booking>
        {
            new Booking { Id = 1, FacilityId = 1, TeamId = teamId, StartTime = DateTime.Now.AddHours(1), EndTime = DateTime.Now.AddHours(2), CreatedById = 1 },
            new Booking { Id = 1, FacilityId = 1, TeamId = teamId, StartTime = DateTime.Now.AddHours(1), EndTime = DateTime.Now.AddHours(2), CreatedById = 1 } // Duplicate
        };
        var bookingDtos = new List<BookingDto>
        {
            new BookingDto { Id = 1, FacilityId = 1, TeamId = teamId, StartTime = DateTime.Now.AddHours(1), EndTime = DateTime.Now.AddHours(2), CreatedById = 1 },
            new BookingDto { Id = 1, FacilityId = 1, TeamId = teamId, StartTime = DateTime.Now.AddHours(1), EndTime = DateTime.Now.AddHours(2), CreatedById = 1 } // Duplicate
        };

        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ReturnsAsync(bookings);
        _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingDtos);

        // Act
        var result = await _controller.GetBookingsByTeam(teamId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<BookingDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBookings = Assert.IsType<List<BookingDto>>(okResult.Value);
        Assert.Equal(2, returnedBookings.Count);
    }

    [Fact]
    public async Task GetBookingsByTeam_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var teamId = 1;
        _bookingServiceMock.Setup(x => x.GetBookingsByTeamAsync(teamId)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetBookingsByTeam(teamId));
    }

    #endregion

    #region GetBooking Tests

    [Fact]
    public async Task GetBooking_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var booking = new Booking
        {
            Id = 1,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };
        var bookingDto = new BookingDto
        {
            Id = 1,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };

        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(1)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.GetBooking(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
        Assert.Equal(1, returnedBooking.Id);
    }

    [Fact]
    public async Task GetBooking_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(999)).ReturnsAsync((Booking?)null);

        // Act
        var result = await _controller.GetBooking(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetBooking_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(0)).ReturnsAsync((Booking?)null);

        // Act
        var result = await _controller.GetBooking(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetBooking_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(-1)).ReturnsAsync((Booking?)null);

        // Act
        var result = await _controller.GetBooking(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetBooking_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var booking = new Booking
        {
            Id = maxId,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };
        var bookingDto = new BookingDto
        {
            Id = maxId,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };

        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(maxId)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.GetBooking(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
        Assert.Equal(maxId, returnedBooking.Id);
    }

    [Fact]
    public async Task GetBooking_ReturnsOkResult_WithComplexBookingData()
    {
        // Arrange
        var booking = new Booking
        {
            Id = 1,
            FacilityId = int.MaxValue,
            TeamId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-1),
            EndTime = DateTime.MaxValue,
            CreatedById = int.MaxValue
        };
        var bookingDto = new BookingDto
        {
            Id = 1,
            FacilityId = int.MaxValue,
            TeamId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-1),
            EndTime = DateTime.MaxValue,
            CreatedById = int.MaxValue
        };

        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(1)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.GetBooking(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(okResult.Value);
        Assert.Equal(int.MaxValue, returnedBooking.FacilityId);
    }

    [Fact]
    public async Task GetBooking_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(1)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetBooking(1));
    }

    [Fact]
    public async Task GetBooking_ThrowsException_WhenMapperThrowsException()
    {
        // Arrange
        var booking = new Booking { Id = 1, FacilityId = 1, TeamId = 1, StartTime = DateTime.Now, EndTime = DateTime.Now.AddHours(1), CreatedById = 1 };

        _bookingServiceMock.Setup(x => x.GetBookingByIdAsync(1)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Throws(new Exception("Mapping error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetBooking(1));
    }

    #endregion

    #region CheckBookingConflict Tests

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithNoConflict()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.False(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithConflict()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.True(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithZeroFacilityId()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = 0,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.False(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithNegativeFacilityId()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = -1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.False(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithPastTimes()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = 1,
            StartTime = DateTime.Now.AddHours(-2),
            EndTime = DateTime.Now.AddHours(-1)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.False(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ReturnsOkResult_WithMaxDateTimes()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-1),
            EndTime = DateTime.MaxValue
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.CheckBookingConflict(conflictDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<bool>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var hasConflict = Assert.IsType<bool>(okResult.Value);
        Assert.True(hasConflict);
    }

    [Fact]
    public async Task CheckBookingConflict_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var conflictDto = new BookingConflictDto
        {
            FacilityId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(conflictDto.FacilityId, conflictDto.StartTime, conflictDto.EndTime))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.CheckBookingConflict(conflictDto));
    }

    #endregion

    #region CreateBooking Tests

    [Fact]
    public async Task CreateBooking_ReturnsCreatedAtActionResult_WithValidData()
    {
        // Arrange
        var createBookingDto = new CreateBookingDto
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };
        var booking = new Booking
        {
            Id = 1,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };
        var bookingDto = new BookingDto
        {
            Id = 1,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(createBookingDto.FacilityId, createBookingDto.StartTime, createBookingDto.EndTime))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<Booking>(createBookingDto)).Returns(booking);
        _bookingServiceMock.Setup(x => x.CreateBookingAsync(booking)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.CreateBooking(createBookingDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(createdAtActionResult.Value);
        Assert.Equal("GetBooking", createdAtActionResult.ActionName);
        Assert.Equal(1, returnedBooking.Id);
    }

    [Fact]
    public async Task CreateBooking_ReturnsBadRequest_WhenConflictExists()
    {
        // Arrange
        var createBookingDto = new CreateBookingDto
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(createBookingDto.FacilityId, createBookingDto.StartTime, createBookingDto.EndTime))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.CreateBooking(createBookingDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Contains("Booking conflict detected", badRequestResult.Value.ToString());
    }

    [Fact]
    public async Task CreateBooking_ReturnsCreatedAtActionResult_WithNullDto()
    {
        // Arrange - null input should cause exception before conflict check
        CreateBookingDto createBookingDto = null;

        // Act & Assert
        await Assert.ThrowsAsync<NullReferenceException>(() => _controller.CreateBooking(createBookingDto));
    }

    [Fact]
    public async Task CreateBooking_ReturnsCreatedAtActionResult_WithMissingRequiredFields()
    {
        // Arrange - missing FacilityId and TeamId
        var createBookingDto = new CreateBookingDto
        {
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(0, createBookingDto.StartTime, createBookingDto.EndTime))
            .ReturnsAsync(false);

        // Since CreateBookingDto has [Required] attributes, validation should fail, but testing logic flow
        var booking = new Booking
        {
            Id = 1,
            FacilityId = 0,
            TeamId = 0,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };
        var bookingDto = new BookingDto
        {
            Id = 1,
            FacilityId = 0,
            TeamId = 0,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };

        _mapperMock.Setup(x => x.Map<Booking>(createBookingDto)).Returns(booking);
        _bookingServiceMock.Setup(x => x.CreateBookingAsync(booking)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.CreateBooking(createBookingDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(createdAtActionResult.Value);
        Assert.Equal(0, returnedBooking.FacilityId);
    }

    [Fact]
    public async Task CreateBooking_ReturnsCreatedAtActionResult_WithExtremeValues()
    {
        // Arrange
        var createBookingDto = new CreateBookingDto
        {
            FacilityId = int.MaxValue,
            TeamId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-2),
            EndTime = DateTime.MaxValue.AddHours(-1)
        };
        var booking = new Booking
        {
            Id = 1,
            FacilityId = int.MaxValue,
            TeamId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-2),
            EndTime = DateTime.MaxValue.AddHours(-1),
            CreatedById = 1
        };
        var bookingDto = new BookingDto
        {
            Id = 1,
            FacilityId = int.MaxValue,
            TeamId = int.MaxValue,
            StartTime = DateTime.MaxValue.AddHours(-2),
            EndTime = DateTime.MaxValue.AddHours(-1),
            CreatedById = 1
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(createBookingDto.FacilityId, createBookingDto.StartTime, createBookingDto.EndTime))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<Booking>(createBookingDto)).Returns(booking);
        _bookingServiceMock.Setup(x => x.CreateBookingAsync(booking)).ReturnsAsync(booking);
        _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

        // Act
        var result = await _controller.CreateBooking(createBookingDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<BookingDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedBooking = Assert.IsType<BookingDto>(createdAtActionResult.Value);
        Assert.Equal(int.MaxValue, returnedBooking.FacilityId);
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenConflictCheckThrowsException()
    {
        // Arrange
        var createBookingDto = new CreateBookingDto
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(createBookingDto.FacilityId, createBookingDto.StartTime, createBookingDto.EndTime))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.CreateBooking(createBookingDto));
    }

    [Fact]
    public async Task CreateBooking_ThrowsException_WhenCreateBookingThrowsException()
    {
        // Arrange
        var createBookingDto = new CreateBookingDto
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2)
        };
        var booking = new Booking
        {
            Id = 1,
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Now.AddHours(1),
            EndTime = DateTime.Now.AddHours(2),
            CreatedById = 1
        };

        _bookingServiceMock.Setup(x => x.HasBookingConflictAsync(createBookingDto.FacilityId, createBookingDto.StartTime, createBookingDto.EndTime))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<Booking>(createBookingDto)).Returns(booking);
        _bookingServiceMock.Setup(x => x.CreateBookingAsync(booking)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.CreateBooking(createBookingDto));
    }

    #endregion

    #region CancelBooking Tests

    [Fact]
    public async Task CancelBooking_ReturnsNoContent_WithValidId()
    {
        // Arrange
        var bookingId = 1;
        _bookingServiceMock.Setup(x => x.CancelBookingAsync(bookingId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelBooking(bookingId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CancelBooking_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        var bookingId = 0;
        _bookingServiceMock.Setup(x => x.CancelBookingAsync(bookingId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelBooking(bookingId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CancelBooking_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        var bookingId = -1;
        _bookingServiceMock.Setup(x => x.CancelBookingAsync(bookingId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelBooking(bookingId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CancelBooking_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var bookingId = int.MaxValue;
        _bookingServiceMock.Setup(x => x.CancelBookingAsync(bookingId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CancelBooking(bookingId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CancelBooking_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var bookingId = 1;
        _bookingServiceMock.Setup(x => x.CancelBookingAsync(bookingId)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.CancelBooking(bookingId));
    }

    #endregion
}