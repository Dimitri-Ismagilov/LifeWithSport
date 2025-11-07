
using System;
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

public class MembershipsControllerTests
{
    private readonly Mock<IMembershipService> _membershipServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly MembershipsController _controller;

    public MembershipsControllerTests()
    {
        _membershipServiceMock = new Mock<IMembershipService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new MembershipsController(_membershipServiceMock.Object, _mapperMock.Object);
    }

    #region GetAllMemberships Tests

    [Fact]
    public async Task GetAllMemberships_ReturnsOkResult_WithMembershipsList()
    {
        // Arrange
        var memberships = new List<Membership>
        {
            new Membership
            {
                Id = 1,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            },
            new Membership
            {
                Id = 2,
                PersonId = 2,
                ClubId = 2,
                Amount = 200.00m,
                DueDate = DateTime.UtcNow.AddDays(60),
                PaymentStatus = PaymentStatus.Paid
            }
        };
        var membershipDtos = new List<MembershipDto>
        {
            new MembershipDto
            {
                Id = 1,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            },
            new MembershipDto
            {
                Id = 2,
                PersonId = 2,
                ClubId = 2,
                Amount = 200.00m,
                DueDate = DateTime.UtcNow.AddDays(60),
                PaymentStatus = PaymentStatus.Paid
            }
        };

        _membershipServiceMock.Setup(x => x.GetAllMembershipsAsync()).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetAllMemberships();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Equal(2, returnedMemberships.Count);
    }

    [Fact]
    public async Task GetAllMemberships_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetAllMembershipsAsync()).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetAllMemberships();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetAllMemberships_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var memberships = new List<Membership>();
        for (int i = 1; i <= 1000; i++)
        {
            memberships.Add(new Membership
            {
                Id = i,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            });
        }
        var membershipDtos = new List<MembershipDto>();
        for (int i = 1; i <= 1000; i++)
        {
            membershipDtos.Add(new MembershipDto
            {
                Id = i,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            });
        }

        _membershipServiceMock.Setup(x => x.GetAllMembershipsAsync()).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetAllMemberships();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Equal(1000, returnedMemberships.Count);
    }

    [Fact]
    public async Task GetAllMemberships_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        _membershipServiceMock.Setup(x => x.GetAllMembershipsAsync()).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetAllMemberships());
    }

    [Fact]
    public async Task GetAllMemberships_ThrowsException_WhenMapperThrowsException()
    {
        // Arrange
        var memberships = new List<Membership>
        {
            new Membership { Id = 1, PersonId = 1, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow, PaymentStatus = PaymentStatus.Unpaid }
        };

        _membershipServiceMock.Setup(x => x.GetAllMembershipsAsync()).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Throws(new Exception("Mapping error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetAllMemberships());
    }

    #endregion

    #region GetMembershipsByPerson Tests

    [Fact]
    public async Task GetMembershipsByPerson_ReturnsOkResult_WithValidPersonId()
    {
        // Arrange
        var personId = 1;
        var memberships = new List<Membership>
        {
            new Membership
            {
                Id = 1,
                PersonId = personId,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            }
        };
        var membershipDtos = new List<MembershipDto>
        {
            new MembershipDto
            {
                Id = 1,
                PersonId = personId,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            }
        };

        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByPerson(personId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Single(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByPerson_ReturnsOkResult_WithZeroPersonId()
    {
        // Arrange
        var personId = 0;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByPerson(personId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByPerson_ReturnsOkResult_WithNegativePersonId()
    {
        // Arrange
        var personId = -1;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByPerson(personId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByPerson_ReturnsOkResult_WithMaxIntPersonId()
    {
        // Arrange
        var personId = int.MaxValue;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByPerson(personId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByPerson_ReturnsOkResult_WithDuplicateMemberships()
    {
        // Arrange
        var personId = 1;
        var memberships = new List<Membership>
        {
            new Membership { Id = 1, PersonId = personId, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid },
            new Membership { Id = 1, PersonId = personId, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid } // Duplicate
        };
        var membershipDtos = new List<MembershipDto>
        {
            new MembershipDto { Id = 1, PersonId = personId, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid },
            new MembershipDto { Id = 1, PersonId = personId, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid } // Duplicate
        };

        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByPerson(personId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Equal(2, returnedMemberships.Count);
    }

    [Fact]
    public async Task GetMembershipsByPerson_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var personId = 1;
        _membershipServiceMock.Setup(x => x.GetMembershipsByPersonAsync(personId)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetMembershipsByPerson(personId));
    }

    #endregion

    #region GetMembershipsByClub Tests

    [Fact]
    public async Task GetMembershipsByClub_ReturnsOkResult_WithValidClubId()
    {
        // Arrange
        var clubId = 1;
        var memberships = new List<Membership>
        {
            new Membership
            {
                Id = 1,
                PersonId = 1,
                ClubId = clubId,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            }
        };
        var membershipDtos = new List<MembershipDto>
        {
            new MembershipDto
            {
                Id = 1,
                PersonId = 1,
                ClubId = clubId,
                Amount = 100.00m,
                DueDate = DateTime.UtcNow.AddDays(30),
                PaymentStatus = PaymentStatus.Unpaid
            }
        };

        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByClub(clubId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Single(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByClub_ReturnsOkResult_WithZeroClubId()
    {
        // Arrange
        var clubId = 0;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByClub(clubId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByClub_ReturnsOkResult_WithNegativeClubId()
    {
        // Arrange
        var clubId = -1;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByClub(clubId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByClub_ReturnsOkResult_WithMaxIntClubId()
    {
        // Arrange
        var clubId = int.MaxValue;
        var memberships = new List<Membership>();
        var membershipDtos = new List<MembershipDto>();

        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByClub(clubId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Empty(returnedMemberships);
    }

    [Fact]
    public async Task GetMembershipsByClub_ReturnsOkResult_WithDuplicateMemberships()
    {
        // Arrange
        var clubId = 1;
        var memberships = new List<Membership>
        {
            new Membership { Id = 1, PersonId = 1, ClubId = clubId, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid },
            new Membership { Id = 1, PersonId = 1, ClubId = clubId, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid } // Duplicate
        };
        var membershipDtos = new List<MembershipDto>
        {
            new MembershipDto { Id = 1, PersonId = 1, ClubId = clubId, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid },
            new MembershipDto { Id = 1, PersonId = 1, ClubId = clubId, Amount = 100.00m, DueDate = DateTime.UtcNow.AddDays(30), PaymentStatus = PaymentStatus.Unpaid } // Duplicate
        };

        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ReturnsAsync(memberships);
        _mapperMock.Setup(x => x.Map<IEnumerable<MembershipDto>>(memberships)).Returns(membershipDtos);

        // Act
        var result = await _controller.GetMembershipsByClub(clubId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<MembershipDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMemberships = Assert.IsType<List<MembershipDto>>(okResult.Value);
        Assert.Equal(2, returnedMemberships.Count);
    }

    [Fact]
    public async Task GetMembershipsByClub_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var clubId = 1;
        _membershipServiceMock.Setup(x => x.GetMembershipsByClubAsync(clubId)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetMembershipsByClub(clubId));
    }

    #endregion

    #region GetMembership Tests

    [Fact]
    public async Task GetMembership_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var membership = new Membership
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(1)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.GetMembership(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(okResult.Value);
        Assert.Equal(1, returnedMembership.Id);
    }

    [Fact]
    public async Task GetMembership_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(999)).ReturnsAsync((Membership?)null);

        // Act
        var result = await _controller.GetMembership(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetMembership_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(0)).ReturnsAsync((Membership?)null);

        // Act
        var result = await _controller.GetMembership(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetMembership_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(-1)).ReturnsAsync((Membership?)null);

        // Act
        var result = await _controller.GetMembership(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetMembership_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var membership = new Membership
        {
            Id = maxId,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membershipDto = new MembershipDto
        {
            Id = maxId,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(maxId)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.GetMembership(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(okResult.Value);
        Assert.Equal(maxId, returnedMembership.Id);
    }

    [Fact]
    public async Task GetMembership_ReturnsOkResult_WithComplexMembershipData()
    {
        // Arrange
        var membership = new Membership
        {
            Id = 1,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(1)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.GetMembership(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(okResult.Value);
        Assert.Equal(int.MaxValue, returnedMembership.PersonId);
    }

    [Fact]
    public async Task GetMembership_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(1)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetMembership(1));
    }

    [Fact]
    public async Task GetMembership_ThrowsException_WhenMapperThrowsException()
    {
        // Arrange
        var membership = new Membership { Id = 1, PersonId = 1, ClubId = 1, Amount = 100.00m, DueDate = DateTime.UtcNow, PaymentStatus = PaymentStatus.Unpaid };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(1)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Throws(new Exception("Mapping error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.GetMembership(1));
    }

    #endregion

    #region CreateMembership Tests

    [Fact]
    public async Task CreateMembership_ReturnsCreatedAtActionResult_WithValidData()
    {
        // Arrange
        var createMembershipDto = new CreateMembershipDto
        {
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(createMembershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.CreateMembershipAsync(membership)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.CreateMembership(createMembershipDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(createdAtActionResult.Value);
        Assert.Equal("GetMembership", createdAtActionResult.ActionName);
        Assert.Equal(1, returnedMembership.Id);
    }

    [Fact]
    public async Task CreateMembership_ReturnsCreatedAtActionResult_WithNullDto()
    {
        // Arrange - null input should cause exception before mapping
        CreateMembershipDto createMembershipDto = null;

        // Act & Assert
        await Assert.ThrowsAsync<NullReferenceException>(() => _controller.CreateMembership(createMembershipDto));
    }

    [Fact]
    public async Task CreateMembership_ReturnsCreatedAtActionResult_WithMissingRequiredFields()
    {
        // Arrange - missing PersonId and ClubId
        var createMembershipDto = new CreateMembershipDto
        {
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30)
        };

        // Since CreateMembershipDto has [Required] attributes, validation should fail, but testing logic flow
        var membership = new Membership
        {
            Id = 1,
            PersonId = 0,
            ClubId = 0,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = 0,
            ClubId = 0,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(createMembershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.CreateMembershipAsync(membership)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.CreateMembership(createMembershipDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(createdAtActionResult.Value);
        Assert.Equal(0, returnedMembership.PersonId);
    }

    [Fact]
    public async Task CreateMembership_ReturnsCreatedAtActionResult_WithExtremeValues()
    {
        // Arrange
        var createMembershipDto = new CreateMembershipDto
        {
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };
        var membership = new Membership
        {
            Id = 1,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };

        _mapperMock.Setup(x => x.Map<Membership>(createMembershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.CreateMembershipAsync(membership)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.CreateMembership(createMembershipDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(createdAtActionResult.Value);
        Assert.Equal(int.MaxValue, returnedMembership.PersonId);
    }

    [Fact]
    public async Task CreateMembership_ReturnsCreatedAtActionResult_WithPastDueDate()
    {
        // Arrange
        var createMembershipDto = new CreateMembershipDto
        {
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(-30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(-30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membershipDto = new MembershipDto
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(-30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(createMembershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.CreateMembershipAsync(membership)).ReturnsAsync(membership);
        _mapperMock.Setup(x => x.Map<MembershipDto>(membership)).Returns(membershipDto);

        // Act
        var result = await _controller.CreateMembership(createMembershipDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<MembershipDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedMembership = Assert.IsType<MembershipDto>(createdAtActionResult.Value);
        Assert.True(returnedMembership.DueDate < DateTime.UtcNow);
    }

    [Fact]
    public async Task CreateMembership_ThrowsException_WhenCreateMembershipThrowsException()
    {
        // Arrange
        var createMembershipDto = new CreateMembershipDto
        {
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = 1,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(createMembershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.CreateMembershipAsync(membership)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.CreateMembership(createMembershipDto));
    }

    #endregion

    #region UpdateMembership Tests

    [Fact]
    public async Task UpdateMembership_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var id = 1;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsBadRequest_WhenIdMismatch()
    {
        // Arrange
        var id = 1;
        var membershipDto = new MembershipDto
        {
            Id = 2, // Different ID
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsBadRequest_WhenDtoIsNull()
    {
        // Arrange
        var id = 1;
        MembershipDto membershipDto = null;

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        var id = 0;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        var id = -1;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var id = int.MaxValue;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ReturnsNoContent_WithExtremeValues()
    {
        // Arrange
        var id = 1;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = int.MaxValue,
            ClubId = int.MaxValue,
            Amount = decimal.MaxValue,
            DueDate = DateTime.MaxValue,
            PaymentStatus = PaymentStatus.Paid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembership(id, membershipDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembership_ThrowsException_WhenUpdateMembershipThrowsException()
    {
        // Arrange
        var id = 1;
        var membershipDto = new MembershipDto
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var membership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };

        _mapperMock.Setup(x => x.Map<Membership>(membershipDto)).Returns(membership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(membership)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.UpdateMembership(id, membershipDto));
    }

    #endregion

    #region UpdateMembershipStatus Tests

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var id = 1;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };
        var existingMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var updatedMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync(existingMembership);
        _mapperMock.Setup(x => x.Map(statusDto, existingMembership)).Returns(updatedMembership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(updatedMembership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsBadRequest_WhenStatusDtoIsNull()
    {
        // Arrange
        var id = 1;
        UpdateMembershipStatusDto statusDto = null;

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsNotFound_WhenMembershipNotExists()
    {
        // Arrange
        var id = 1;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync((Membership?)null);

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        var id = 0;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };
        var existingMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var updatedMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync(existingMembership);
        _mapperMock.Setup(x => x.Map(statusDto, existingMembership)).Returns(updatedMembership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(updatedMembership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        var id = -1;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };
        var existingMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var updatedMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync(existingMembership);
        _mapperMock.Setup(x => x.Map(statusDto, existingMembership)).Returns(updatedMembership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(updatedMembership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var id = int.MaxValue;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };
        var existingMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var updatedMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync(existingMembership);
        _mapperMock.Setup(x => x.Map(statusDto, existingMembership)).Returns(updatedMembership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(updatedMembership)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateMembershipStatus(id, statusDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateMembershipStatus_ThrowsException_WhenGetMembershipThrowsException()
    {
        // Arrange
        var id = 1;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.UpdateMembershipStatus(id, statusDto));
    }

    [Fact]
    public async Task UpdateMembershipStatus_ThrowsException_WhenUpdateMembershipThrowsException()
    {
        // Arrange
        var id = 1;
        var statusDto = new UpdateMembershipStatusDto
        {
            PaymentStatus = PaymentStatus.Paid
        };
        var existingMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Unpaid
        };
        var updatedMembership = new Membership
        {
            Id = id,
            PersonId = 1,
            ClubId = 1,
            Amount = 100.00m,
            DueDate = DateTime.UtcNow.AddDays(30),
            PaymentStatus = PaymentStatus.Paid
        };

        _membershipServiceMock.Setup(x => x.GetMembershipByIdAsync(id)).ReturnsAsync(existingMembership);
        _mapperMock.Setup(x => x.Map(statusDto, existingMembership)).Returns(updatedMembership);
        _membershipServiceMock.Setup(x => x.UpdateMembershipAsync(updatedMembership)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.UpdateMembershipStatus(id, statusDto));
    }

    #endregion

    #region DeleteMembership Tests

    [Fact]
    public async Task DeleteMembership_ReturnsNoContent_WithValidId()
    {
        // Arrange
        var id = 1;
        _membershipServiceMock.Setup(x => x.DeleteMembershipAsync(id)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteMembership(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteMembership_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        var id = 0;
        _membershipServiceMock.Setup(x => x.DeleteMembershipAsync(id)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteMembership(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteMembership_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        var id = -1;
        _membershipServiceMock.Setup(x => x.DeleteMembershipAsync(id)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteMembership(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteMembership_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var id = int.MaxValue;
        _membershipServiceMock.Setup(x => x.DeleteMembershipAsync(id)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteMembership(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteMembership_ThrowsException_WhenServiceThrowsException()
    {
        // Arrange
        var id = 1;
        _membershipServiceMock.Setup(x => x.DeleteMembershipAsync(id)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _controller.DeleteMembership(id));
    }

    #endregion
}
       