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

public class CalloutServiceTests
{
    private readonly Mock<IRepository<Callout>> _calloutRepositoryMock;
    private readonly CalloutService _calloutService;
    private readonly List<Callout> _testCallouts;

    public CalloutServiceTests()
    {
        _calloutRepositoryMock = new Mock<IRepository<Callout>>();
        _calloutService = new CalloutService(_calloutRepositoryMock.Object);
        _testCallouts = TestDataFactory.GetCallouts();
    }

    [Fact]
    public async Task GetAllCalloutsAsync_ExistingCallouts_ReturnsAllCallouts()
    {
        // Arrange
        _calloutRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testCallouts);

        // Act
        var result = await _calloutService.GetAllCalloutsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _calloutRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllCalloutsAsync_NoCallouts_ReturnsEmptyList()
    {
        // Arrange
        _calloutRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Callout>());

        // Act
        var result = await _calloutService.GetAllCalloutsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _calloutRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCalloutByIdAsync_ExistingCallout_ReturnsCallout()
    {
        // Arrange
        var testCallout = _testCallouts.First();
        _calloutRepositoryMock.Setup(x => x.GetByIdAsync(testCallout.Id)).ReturnsAsync(testCallout);

        // Act
        var result = await _calloutService.GetCalloutByIdAsync(testCallout.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testCallout.Id, result.Id);
        Assert.Equal(testCallout.Message, result.Message);
        _calloutRepositoryMock.Verify(x => x.GetByIdAsync(testCallout.Id), Times.Once);
    }

    [Fact]
    public async Task GetCalloutByIdAsync_NonExistingCallout_ReturnsNull()
    {
        // Arrange
        _calloutRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Callout)null);

        // Act
        var result = await _calloutService.GetCalloutByIdAsync(999);

        // Assert
        Assert.Null(result);
        _calloutRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetCalloutsByBookingAsync_ExistingBooking_ReturnsCallouts()
    {
        // Arrange
        var bookingId = 1;
        var bookingCallouts = _testCallouts.Where(c => c.BookingId == bookingId);
        _calloutRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testCallouts);

        // Act
        var result = await _calloutService.GetCalloutsByBookingAsync(bookingId);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Träning imorgon kl 10:00", result.First().Message);
        _calloutRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCalloutsByBookingAsync_BookingWithNoCallouts_ReturnsEmptyList()
    {
        // Arrange
        var bookingId = 999;
        _calloutRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testCallouts);

        // Act
        var result = await _calloutService.GetCalloutsByBookingAsync(bookingId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _calloutRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateCalloutAsync_ValidCallout_SetsSentAtAndReturnsCreatedCallout()
    {
        // Arrange
        var newCallout = new Callout
        {
            BookingId = 1,
            Message = "Ny träning"
        };
        _calloutRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Callout>())).Returns(Task.CompletedTask);
        _calloutRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _calloutService.CreateCalloutAsync(newCallout);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Ny träning", result.Message);
        Assert.True(result.SentAt > DateTime.UtcNow.AddMinutes(-1));
        Assert.True(result.SentAt <= DateTime.UtcNow);
        _calloutRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Callout>()), Times.Once);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateCalloutAsync_NullCallout_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _calloutService.CreateCalloutAsync(null));
    }

    [Fact]
    public async Task CreateCalloutAsync_CalloutWithInvalidBookingId_ThrowsArgumentException()
    {
        // Arrange
        var invalidCallout = new Callout { BookingId = 0 };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _calloutService.CreateCalloutAsync(invalidCallout));
    }

    [Fact]
    public async Task UpdateCalloutAsync_ValidCallout_UpdatesSuccessfully()
    {
        // Arrange
        var existingCallout = _testCallouts.First();
        var updatedCallout = new Callout
        {
            Id = existingCallout.Id,
            BookingId = existingCallout.BookingId,
            SentAt = existingCallout.SentAt,
            Message = "Updated message"
        };
        _calloutRepositoryMock.Setup(x => x.UpdateAsync(updatedCallout)).Returns(Task.CompletedTask);
        _calloutRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _calloutService.UpdateCalloutAsync(updatedCallout);

        // Assert
        _calloutRepositoryMock.Verify(x => x.UpdateAsync(updatedCallout), Times.Once);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateCalloutAsync_NullCallout_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _calloutService.UpdateCalloutAsync(null));
    }

    [Fact]
    public async Task SendCalloutAsync_ExistingCallout_UpdatesSentAt()
    {
        // Arrange
        var calloutId = 1;
        var callout = _testCallouts.First();
        _calloutRepositoryMock.Setup(x => x.GetByIdAsync(calloutId)).ReturnsAsync(callout);
        _calloutRepositoryMock.Setup(x => x.UpdateAsync(callout)).Returns(Task.CompletedTask);
        _calloutRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _calloutService.SendCalloutAsync(calloutId);

        // Assert
        Assert.True(callout.SentAt > DateTime.UtcNow.AddMinutes(-1));
        Assert.True(callout.SentAt <= DateTime.UtcNow);
        _calloutRepositoryMock.Verify(x => x.GetByIdAsync(calloutId), Times.Once);
        _calloutRepositoryMock.Verify(x => x.UpdateAsync(callout), Times.Once);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task SendCalloutAsync_NonExistingCallout_DoesNotThrowException()
    {
        // Arrange
        var calloutId = 999;
        _calloutRepositoryMock.Setup(x => x.GetByIdAsync(calloutId)).ReturnsAsync((Callout)null);

        // Act
        await _calloutService.SendCalloutAsync(calloutId);

        // Assert - Should not throw exception, just do nothing gracefully
        _calloutRepositoryMock.Verify(x => x.GetByIdAsync(calloutId), Times.Once);
        _calloutRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Callout>()), Times.Never);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteCalloutAsync_ExistingCallout_DeletesSuccessfully()
    {
        // Arrange
        var calloutId = 1;
        _calloutRepositoryMock.Setup(x => x.DeleteAsync(calloutId)).Returns(Task.CompletedTask);
        _calloutRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _calloutService.DeleteCalloutAsync(calloutId);

        // Assert
        _calloutRepositoryMock.Verify(x => x.DeleteAsync(calloutId), Times.Once);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteCalloutAsync_NonExistingCallout_StillCallsDelete()
    {
        // Arrange
        var calloutId = 999;
        _calloutRepositoryMock.Setup(x => x.DeleteAsync(calloutId)).Returns(Task.CompletedTask);
        _calloutRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _calloutService.DeleteCalloutAsync(calloutId);

        // Assert
        _calloutRepositoryMock.Verify(x => x.DeleteAsync(calloutId), Times.Once);
        _calloutRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}