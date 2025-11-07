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

public class BookingServiceTests
{
    private readonly Mock<IRepository<Booking>> _bookingRepositoryMock;
    private readonly Mock<IRepository<Facility>> _facilityRepositoryMock;
    private readonly BookingService _bookingService;
    private readonly List<Booking> _testBookings;
    private readonly List<Facility> _testFacilities;

    public BookingServiceTests()
    {
        _bookingRepositoryMock = new Mock<IRepository<Booking>>();
        _facilityRepositoryMock = new Mock<IRepository<Facility>>();
        _bookingService = new BookingService(_bookingRepositoryMock.Object, _facilityRepositoryMock.Object);
        _testBookings = TestDataFactory.GetBookings();
        _testFacilities = TestDataFactory.GetFacilities();
    }

    [Fact]
    public async Task GetBookingsByFacilityAsync_ExistingFacility_ReturnsBookings()
    {
        // Arrange
        var facilityId = 1;
        var from = DateTime.Parse("2025-11-01");
        var to = DateTime.Parse("2025-11-30");
        var facilityBookings = _testBookings.Where(b => b.FacilityId == facilityId &&
            b.StartTime >= from && b.EndTime <= to);
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.GetBookingsByFacilityAsync(facilityId, from, to);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Ullevi Fotbollsplan", result.First().Facility.Name);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetBookingsByFacilityAsync_FacilityWithNoBookings_ReturnsEmptyList()
    {
        // Arrange
        var facilityId = 999;
        var from = DateTime.Parse("2025-11-01");
        var to = DateTime.Parse("2025-11-30");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.GetBookingsByFacilityAsync(facilityId, from, to);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetBookingsByTeamAsync_ExistingTeam_ReturnsBookings()
    {
        // Arrange
        var teamId = 1;
        var teamBookings = _testBookings.Where(b => b.TeamId == teamId);
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.GetBookingsByTeamAsync(teamId);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("GIF P19-01", result.First().Team.Name);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetBookingsByTeamAsync_TeamWithNoBookings_ReturnsEmptyList()
    {
        // Arrange
        var teamId = 999;
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.GetBookingsByTeamAsync(teamId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ExistingBooking_ReturnsBooking()
    {
        // Arrange
        var testBooking = _testBookings.First();
        _bookingRepositoryMock.Setup(x => x.GetByIdAsync(testBooking.Id)).ReturnsAsync(testBooking);

        // Act
        var result = await _bookingService.GetBookingByIdAsync(testBooking.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testBooking.Id, result.Id);
        Assert.Equal(testBooking.FacilityId, result.FacilityId);
        _bookingRepositoryMock.Verify(x => x.GetByIdAsync(testBooking.Id), Times.Once);
    }

    [Fact]
    public async Task GetBookingByIdAsync_NonExistingBooking_ReturnsNull()
    {
        // Arrange
        _bookingRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Booking)null);

        // Act
        var result = await _bookingService.GetBookingByIdAsync(999);

        // Assert
        Assert.Null(result);
        _bookingRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task HasBookingConflictAsync_NoConflict_ReturnsFalse()
    {
        // Arrange
        var facilityId = 1;
        var start = DateTime.Parse("2025-12-01 10:00:00");
        var end = DateTime.Parse("2025-12-01 12:00:00");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.HasBookingConflictAsync(facilityId, start, end);

        // Assert
        Assert.False(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task HasBookingConflictAsync_ExactTimeConflict_ReturnsTrue()
    {
        // Arrange
        var facilityId = 1;
        var start = DateTime.Parse("2025-11-10 10:00:00");
        var end = DateTime.Parse("2025-11-10 12:00:00");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.HasBookingConflictAsync(facilityId, start, end);

        // Assert
        Assert.True(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task HasBookingConflictAsync_OverlappingConflict_ReturnsTrue()
    {
        // Arrange
        var facilityId = 1;
        var start = DateTime.Parse("2025-11-10 11:00:00");
        var end = DateTime.Parse("2025-11-10 13:00:00");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.HasBookingConflictAsync(facilityId, start, end);

        // Assert
        Assert.True(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task HasBookingConflictAsync_EnclosingConflict_ReturnsTrue()
    {
        // Arrange
        var facilityId = 1;
        var start = DateTime.Parse("2025-11-10 09:00:00");
        var end = DateTime.Parse("2025-11-10 13:00:00");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.HasBookingConflictAsync(facilityId, start, end);

        // Assert
        Assert.True(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task HasBookingConflictAsync_DifferentFacility_NoConflict()
    {
        // Arrange
        var facilityId = 2; // Different facility
        var start = DateTime.Parse("2025-11-10 10:00:00");
        var end = DateTime.Parse("2025-11-10 12:00:00");
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act
        var result = await _bookingService.HasBookingConflictAsync(facilityId, start, end);

        // Assert
        Assert.False(result);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateBookingAsync_ValidBookingNoConflict_ReturnsCreatedBooking()
    {
        // Arrange
        var newBooking = new Booking
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Parse("2025-12-01 10:00:00"),
            EndTime = DateTime.Parse("2025-12-01 12:00:00"),
            CreatedById = 4
        };
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);
        _bookingRepositoryMock.Setup(x => x.AddAsync(newBooking)).Returns(Task.CompletedTask);
        _bookingRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _bookingService.CreateBookingAsync(newBooking);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newBooking.FacilityId, result.FacilityId);
        Assert.Equal(newBooking.TeamId, result.TeamId);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
        _bookingRepositoryMock.Verify(x => x.AddAsync(newBooking), Times.Once);
        _bookingRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateBookingAsync_BookingWithConflict_ThrowsException()
    {
        // Arrange
        var conflictingBooking = new Booking
        {
            FacilityId = 1,
            TeamId = 1,
            StartTime = DateTime.Parse("2025-11-10 10:00:00"),
            EndTime = DateTime.Parse("2025-11-10 12:00:00"),
            CreatedById = 4
        };
        _bookingRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testBookings);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _bookingService.CreateBookingAsync(conflictingBooking));
        Assert.Contains("Booking conflict detected", exception.Message);
        _bookingRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
        _bookingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_NullBooking_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _bookingService.CreateBookingAsync(null));
    }

    [Fact]
    public async Task CancelBookingAsync_ExistingBooking_DeletesSuccessfully()
    {
        // Arrange
        var bookingId = 1;
        _bookingRepositoryMock.Setup(x => x.DeleteAsync(bookingId)).Returns(Task.CompletedTask);
        _bookingRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _bookingService.CancelBookingAsync(bookingId);

        // Assert
        _bookingRepositoryMock.Verify(x => x.DeleteAsync(bookingId), Times.Once);
        _bookingRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}