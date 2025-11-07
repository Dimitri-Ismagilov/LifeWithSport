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

public class MembershipServiceTests
{
    private readonly Mock<IRepository<Membership>> _membershipRepositoryMock;
    private readonly MembershipService _membershipService;
    private readonly List<Membership> _testMemberships;

    public MembershipServiceTests()
    {
        _membershipRepositoryMock = new Mock<IRepository<Membership>>();
        _membershipService = new MembershipService(_membershipRepositoryMock.Object);
        _testMemberships = TestDataFactory.GetMemberships();
    }

    [Fact]
    public async Task GetAllMembershipsAsync_ExistingMemberships_ReturnsAllMemberships()
    {
        // Arrange
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testMemberships);

        // Act
        var result = await _membershipService.GetAllMembershipsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count());
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllMembershipsAsync_NoMemberships_ReturnsEmptyList()
    {
        // Arrange
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Membership>());

        // Act
        var result = await _membershipService.GetAllMembershipsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMembershipByIdAsync_ExistingMembership_ReturnsMembership()
    {
        // Arrange
        var testMembership = _testMemberships.First();
        _membershipRepositoryMock.Setup(x => x.GetByIdAsync(testMembership.Id)).ReturnsAsync(testMembership);

        // Act
        var result = await _membershipService.GetMembershipByIdAsync(testMembership.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testMembership.Id, result.Id);
        Assert.Equal(testMembership.Amount, result.Amount);
        _membershipRepositoryMock.Verify(x => x.GetByIdAsync(testMembership.Id), Times.Once);
    }

    [Fact]
    public async Task GetMembershipByIdAsync_NonExistingMembership_ReturnsNull()
    {
        // Arrange
        _membershipRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Membership)null);

        // Act
        var result = await _membershipService.GetMembershipByIdAsync(999);

        // Assert
        Assert.Null(result);
        _membershipRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetMembershipsByPersonAsync_ExistingPerson_ReturnsMemberships()
    {
        // Arrange
        var personId = 1;
        var personMemberships = _testMemberships.Where(m => m.PersonId == personId);
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testMemberships);

        // Act
        var result = await _membershipService.GetMembershipsByPersonAsync(personId);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(PaymentStatus.Paid, result.First().PaymentStatus);
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMembershipsByPersonAsync_PersonWithNoMemberships_ReturnsEmptyList()
    {
        // Arrange
        var personId = 999;
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testMemberships);

        // Act
        var result = await _membershipService.GetMembershipsByPersonAsync(personId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMembershipsByClubAsync_ExistingClub_ReturnsMemberships()
    {
        // Arrange
        var clubId = 1;
        var clubMemberships = _testMemberships.Where(m => m.ClubId == clubId);
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testMemberships);

        // Act
        var result = await _membershipService.GetMembershipsByClubAsync(clubId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count()); // Updated to match actual count from test data
        Assert.All(result, m => Assert.Equal(clubId, m.ClubId));
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMembershipsByClubAsync_ClubWithNoMemberships_ReturnsEmptyList()
    {
        // Arrange
        var clubId = 999;
        _membershipRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testMemberships);

        // Act
        var result = await _membershipService.GetMembershipsByClubAsync(clubId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _membershipRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateMembershipAsync_ValidMembership_ReturnsCreatedMembership()
    {
        // Arrange
        var newMembership = new Membership
        {
            PersonId = 1,
            ClubId = 1,
            Amount = 600.00m,
            DueDate = DateTime.Parse("2025-12-31"),
            PaymentStatus = PaymentStatus.Unpaid
        };
        _membershipRepositoryMock.Setup(x => x.AddAsync(newMembership)).Returns(Task.CompletedTask);
        _membershipRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _membershipService.CreateMembershipAsync(newMembership);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(600.00m, result.Amount);
        Assert.Equal(PaymentStatus.Unpaid, result.PaymentStatus);
        _membershipRepositoryMock.Verify(x => x.AddAsync(newMembership), Times.Once);
        _membershipRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateMembershipAsync_NullMembership_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _membershipService.CreateMembershipAsync(null));
    }

    [Fact]
    public async Task CreateMembershipAsync_MembershipWithNegativeAmount_ThrowsArgumentException()
    {
        // Arrange
        var invalidMembership = new Membership { Amount = -100.00m };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _membershipService.CreateMembershipAsync(invalidMembership));
    }

    [Fact]
    public async Task UpdateMembershipAsync_ValidMembership_UpdatesSuccessfully()
    {
        // Arrange
        var existingMembership = _testMemberships.First();
        var updatedMembership = new Membership
        {
            Id = existingMembership.Id,
            PersonId = existingMembership.PersonId,
            ClubId = existingMembership.ClubId,
            Amount = 550.00m,
            DueDate = existingMembership.DueDate,
            PaymentStatus = PaymentStatus.Paid
        };
        _membershipRepositoryMock.Setup(x => x.UpdateAsync(updatedMembership)).Returns(Task.CompletedTask);
        _membershipRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _membershipService.UpdateMembershipAsync(updatedMembership);

        // Assert
        _membershipRepositoryMock.Verify(x => x.UpdateAsync(updatedMembership), Times.Once);
        _membershipRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateMembershipAsync_NullMembership_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _membershipService.UpdateMembershipAsync(null));
    }

    [Fact]
    public async Task DeleteMembershipAsync_ExistingMembership_DeletesSuccessfully()
    {
        // Arrange
        var membershipId = 1;
        _membershipRepositoryMock.Setup(x => x.DeleteAsync(membershipId)).Returns(Task.CompletedTask);
        _membershipRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _membershipService.DeleteMembershipAsync(membershipId);

        // Assert
        _membershipRepositoryMock.Verify(x => x.DeleteAsync(membershipId), Times.Once);
        _membershipRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteMembershipAsync_MembershipWithPaidStatus_DeletesSuccessfully()
    {
        // Arrange
        var membershipId = 1; // This membership has Paid status
        _membershipRepositoryMock.Setup(x => x.DeleteAsync(membershipId)).Returns(Task.CompletedTask);
        _membershipRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _membershipService.DeleteMembershipAsync(membershipId);

        // Assert
        _membershipRepositoryMock.Verify(x => x.DeleteAsync(membershipId), Times.Once);
        _membershipRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}