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

public class PeopleControllerTests
{
    private readonly Mock<IPersonService> _personServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly PeopleController _controller;

    public PeopleControllerTests()
    {
        _personServiceMock = new Mock<IPersonService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new PeopleController(_personServiceMock.Object, _mapperMock.Object);
    }

    #region GetAllPeople Tests

    [Fact]
    public async Task GetAllPeople_ReturnsOkResult_WithPeopleList()
    {
        // Arrange
        var people = new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                BirthYear = 1990,
                Address = "123 Main St",
                Email = "john.doe@example.com",
                Phone = "123-456-7890",
                Role = PersonRole.Player
            },
            new Person
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                BirthYear = 1985,
                Address = "456 Oak St",
                Email = "jane.smith@example.com",
                Phone = "987-654-3210",
                Role = PersonRole.Coach
            }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                BirthYear = 1990,
                Address = "123 Main St",
                Email = "john.doe@example.com",
                Phone = "123-456-7890",
                Role = PersonRole.Player
            },
            new PersonDto
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                BirthYear = 1985,
                Address = "456 Oak St",
                Email = "jane.smith@example.com",
                Phone = "987-654-3210",
                Role = PersonRole.Coach
            }
        };

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(2, returnedPeople.Count);
    }

    [Fact]
    public async Task GetAllPeople_ReturnsOkResult_WithEmptyList()
    {
        // Arrange
        var people = new List<Person>();
        var personDtos = new List<PersonDto>();

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Empty(returnedPeople);
    }

    [Fact]
    public async Task GetAllPeople_ReturnsOkResult_WithLargeDataset()
    {
        // Arrange
        var people = new List<Person>();
        for (int i = 1; i <= 1000; i++)
        {
            people.Add(new Person
            {
                Id = i,
                FirstName = $"First{i}",
                LastName = $"Last{i}",
                BirthYear = 2000 - i,
                Role = PersonRole.Player
            });
        }
        var personDtos = new List<PersonDto>();
        for (int i = 1; i <= 1000; i++)
        {
            personDtos.Add(new PersonDto
            {
                Id = i,
                FirstName = $"First{i}",
                LastName = $"Last{i}",
                BirthYear = 2000 - i,
                Role = PersonRole.Player
            });
        }

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(1000, returnedPeople.Count);
    }

    [Fact]
    public async Task GetAllPeople_ReturnsOkResult_WithPeopleHavingNullOptionalFields()
    {
        // Arrange
        var people = new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Role = PersonRole.Player
                // BirthYear, Address, Email, Phone, Allergies are null
            }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Role = PersonRole.Player
                // BirthYear, Address, Email, Phone, Allergies are null
            }
        };

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Single(returnedPeople);
        Assert.Null(returnedPeople[0].BirthYear);
    }

    [Fact]
    public async Task GetAllPeople_ReturnsOkResult_WithExtremeBirthYears()
    {
        // Arrange
        var people = new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "Old",
                LastName = "Person",
                BirthYear = 1,
                Role = PersonRole.Admin
            },
            new Person
            {
                Id = 2,
                FirstName = "Young",
                LastName = "Person",
                BirthYear = 9999,
                Role = PersonRole.Player
            }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto
            {
                Id = 1,
                FirstName = "Old",
                LastName = "Person",
                BirthYear = 1,
                Role = PersonRole.Admin
            },
            new PersonDto
            {
                Id = 2,
                FirstName = "Young",
                LastName = "Person",
                BirthYear = 9999,
                Role = PersonRole.Player
            }
        };

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(2, returnedPeople.Count);
        Assert.Equal(1, returnedPeople[0].BirthYear);
        Assert.Equal(9999, returnedPeople[1].BirthYear);
    }

    [Fact]
    public async Task GetAllPeople_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task GetAllPeople_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var people = new List<Person>
        {
            new Person { Id = 1, FirstName = "John", LastName = "Doe", Role = PersonRole.Player }
        };

        _personServiceMock.Setup(x => x.GetAllPersonsAsync()).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.GetAllPeople();

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region GetPeopleByRole Tests

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithValidRole()
    {
        // Arrange
        var role = PersonRole.Player;
        var people = new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Role = role
            }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Role = role
            }
        };

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Single(returnedPeople);
        Assert.Equal(role, returnedPeople[0].Role);
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithCoachRole()
    {
        // Arrange
        var role = PersonRole.Coach;
        var people = new List<Person>
        {
            new Person { Id = 1, FirstName = "Coach", LastName = "Smith", Role = role },
            new Person { Id = 2, FirstName = "Assistant", LastName = "Coach", Role = role }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto { Id = 1, FirstName = "Coach", LastName = "Smith", Role = role },
            new PersonDto { Id = 2, FirstName = "Assistant", LastName = "Coach", Role = role }
        };

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Equal(2, returnedPeople.Count);
        Assert.All(returnedPeople, p => Assert.Equal(role, p.Role));
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithGuardianRole()
    {
        // Arrange
        var role = PersonRole.Guardian;
        var people = new List<Person>();
        var personDtos = new List<PersonDto>();

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Empty(returnedPeople);
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithSportManagerRole()
    {
        // Arrange
        var role = PersonRole.SportManager;
        var people = new List<Person>
        {
            new Person { Id = 1, FirstName = "Sport", LastName = "Manager", Role = role }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto { Id = 1, FirstName = "Sport", LastName = "Manager", Role = role }
        };

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Single(returnedPeople);
        Assert.Equal(role, returnedPeople[0].Role);
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithAdminRole()
    {
        // Arrange
        var role = PersonRole.Admin;
        var people = new List<Person>
        {
            new Person { Id = 1, FirstName = "Admin", LastName = "User", Role = role }
        };
        var personDtos = new List<PersonDto>
        {
            new PersonDto { Id = 1, FirstName = "Admin", LastName = "User", Role = role }
        };

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Single(returnedPeople);
        Assert.Equal(role, returnedPeople[0].Role);
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsOkResult_WithEmptyListForRole()
    {
        // Arrange
        var role = PersonRole.Player;
        var people = new List<Person>();
        var personDtos = new List<PersonDto>();

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Returns(personDtos);

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPeople = Assert.IsType<List<PersonDto>>(okResult.Value);
        Assert.Empty(returnedPeople);
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var role = PersonRole.Player;
        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task GetPeopleByRole_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var role = PersonRole.Coach;
        var people = new List<Person>
        {
            new Person { Id = 1, FirstName = "John", LastName = "Doe", Role = role }
        };

        _personServiceMock.Setup(x => x.GetPersonsByRoleAsync(role)).ReturnsAsync(people);
        _mapperMock.Setup(x => x.Map<IEnumerable<PersonDto>>(people)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.GetPeopleByRole(role);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<PersonDto>>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region GetPerson Tests

    [Fact]
    public async Task GetPerson_ReturnsOkResult_WithValidId()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.GetPerson(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(okResult.Value);
        Assert.Equal(1, returnedPerson.Id);
        Assert.Equal("John", returnedPerson.FirstName);
        Assert.Equal("Doe", returnedPerson.LastName);
    }

    [Fact]
    public async Task GetPerson_ReturnsNotFound_WithInvalidId()
    {
        // Arrange
        _personServiceMock.Setup(x => x.GetPersonByIdAsync(999)).ReturnsAsync((Person?)null);

        // Act
        var result = await _controller.GetPerson(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetPerson_ReturnsNotFound_WithZeroId()
    {
        // Arrange
        _personServiceMock.Setup(x => x.GetPersonByIdAsync(0)).ReturnsAsync((Person?)null);

        // Act
        var result = await _controller.GetPerson(0);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetPerson_ReturnsNotFound_WithNegativeId()
    {
        // Arrange
        _personServiceMock.Setup(x => x.GetPersonByIdAsync(-1)).ReturnsAsync((Person?)null);

        // Act
        var result = await _controller.GetPerson(-1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task GetPerson_ReturnsOkResult_WithMaxIntId()
    {
        // Arrange
        var maxId = int.MaxValue;
        var person = new Person
        {
            Id = maxId,
            FirstName = "Max",
            LastName = "Id",
            Role = PersonRole.Admin
        };
        var personDto = new PersonDto
        {
            Id = maxId,
            FirstName = "Max",
            LastName = "Id",
            Role = PersonRole.Admin
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(maxId)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.GetPerson(maxId);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(okResult.Value);
        Assert.Equal(maxId, returnedPerson.Id);
    }

    [Fact]
    public async Task GetPerson_ReturnsOkResult_WithComplexPersonData()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            FirstName = "Complex",
            LastName = "Person",
            BirthYear = 2023,
            Address = "Very Long Address With Lots Of Characters That Might Cause Issues If Not Handled Properly In The System",
            Allergies = "Many allergies including peanuts, shellfish, dairy, gluten, and various other food items",
            Email = "very-long-email-address-that-might-be-at-the-limits-of-what-is-allowed@very.long.domain.name.com",
            Phone = "+46-70-123-45-67-extra-long-number",
            Role = PersonRole.SportManager
        };
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "Complex",
            LastName = "Person",
            BirthYear = 2023,
            Address = "Very Long Address With Lots Of Characters That Might Cause Issues If Not Handled Properly In The System",
            Allergies = "Many allergies including peanuts, shellfish, dairy, gluten, and various other food items",
            Email = "very-long-email-address-that-might-be-at-the-limits-of-what-is-allowed@very.long.domain.name.com",
            Phone = "+46-70-123-45-67-extra-long-number",
            Role = PersonRole.SportManager
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.GetPerson(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(okResult.Value);
        Assert.Equal("Complex Person", returnedPerson.FullName);
    }

    [Fact]
    public async Task GetPerson_ReturnsOkResult_WithPersonHavingNullOptionalFields()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            FirstName = "Minimal",
            LastName = "Person",
            Role = PersonRole.Player
        };
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "Minimal",
            LastName = "Person",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.GetPerson(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(okResult.Value);
        Assert.Null(returnedPerson.BirthYear);
        Assert.Null(returnedPerson.Address);
        Assert.Null(returnedPerson.Allergies);
        Assert.Null(returnedPerson.Email);
        Assert.Null(returnedPerson.Phone);
    }

    [Fact]
    public async Task GetPerson_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetPerson(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task GetPerson_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var person = new Person { Id = 1, FirstName = "John", LastName = "Doe", Role = PersonRole.Player };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.GetPerson(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region CreatePerson Tests

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithValidData()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal("GetPerson", createdAtActionResult.ActionName);
        Assert.Equal(1, returnedPerson.Id);
        Assert.Equal("John", returnedPerson.FirstName);
        Assert.Equal("Doe", returnedPerson.LastName);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithMinimalData()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Role = PersonRole.Coach
        };
        var person = new Person
        {
            Id = 2,
            FirstName = "Jane",
            LastName = "Smith",
            Role = PersonRole.Coach
        };
        var personDto = new PersonDto
        {
            Id = 2,
            FirstName = "Jane",
            LastName = "Smith",
            Role = PersonRole.Coach
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(2, returnedPerson.Id);
        Assert.Null(returnedPerson.BirthYear);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithGuardianRole()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "Parent",
            LastName = "Guardian",
            Role = PersonRole.Guardian
        };
        var person = new Person
        {
            Id = 3,
            FirstName = "Parent",
            LastName = "Guardian",
            Role = PersonRole.Guardian
        };
        var personDto = new PersonDto
        {
            Id = 3,
            FirstName = "Parent",
            LastName = "Guardian",
            Role = PersonRole.Guardian
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(PersonRole.Guardian, returnedPerson.Role);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithSportManagerRole()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "Sport",
            LastName = "Manager",
            Role = PersonRole.SportManager
        };
        var person = new Person
        {
            Id = 4,
            FirstName = "Sport",
            LastName = "Manager",
            Role = PersonRole.SportManager
        };
        var personDto = new PersonDto
        {
            Id = 4,
            FirstName = "Sport",
            LastName = "Manager",
            Role = PersonRole.SportManager
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(PersonRole.SportManager, returnedPerson.Role);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithAdminRole()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "Admin",
            LastName = "User",
            Role = PersonRole.Admin
        };
        var person = new Person
        {
            Id = 5,
            FirstName = "Admin",
            LastName = "User",
            Role = PersonRole.Admin
        };
        var personDto = new PersonDto
        {
            Id = 5,
            FirstName = "Admin",
            LastName = "User",
            Role = PersonRole.Admin
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(PersonRole.Admin, returnedPerson.Role);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithExtremeBirthYear()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "Oldest",
            LastName = "Person",
            BirthYear = 1,
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 6,
            FirstName = "Oldest",
            LastName = "Person",
            BirthYear = 1,
            Role = PersonRole.Player
        };
        var personDto = new PersonDto
        {
            Id = 6,
            FirstName = "Oldest",
            LastName = "Person",
            BirthYear = 1,
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(1, returnedPerson.BirthYear);
    }

    [Fact]
    public async Task CreatePerson_ReturnsCreatedAtActionResult_WithLongStrings()
    {
        // Arrange
        var longString = new string('A', 500);
        var createPersonDto = new CreatePersonDto
        {
            FirstName = longString,
            LastName = longString,
            Address = longString,
            Allergies = longString,
            Email = longString,
            Phone = longString,
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 7,
            FirstName = longString,
            LastName = longString,
            Address = longString,
            Allergies = longString,
            Email = longString,
            Phone = longString,
            Role = PersonRole.Player
        };
        var personDto = new PersonDto
        {
            Id = 7,
            FirstName = longString,
            LastName = longString,
            Address = longString,
            Allergies = longString,
            Email = longString,
            Phone = longString,
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Returns(personDto);

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnedPerson = Assert.IsType<PersonDto>(createdAtActionResult.Value);
        Assert.Equal(longString, returnedPerson.FirstName);
        Assert.Equal(longString, returnedPerson.LastName);
    }

    [Fact]
    public async Task CreatePerson_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task CreatePerson_ReturnsInternalServerError_WhenMapperThrowsExceptionOnMapToPerson()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task CreatePerson_ReturnsInternalServerError_WhenMapperThrowsExceptionOnMapToDto()
    {
        // Arrange
        var createPersonDto = new CreatePersonDto
        {
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(createPersonDto)).Returns(person);
        _personServiceMock.Setup(x => x.CreatePersonAsync(person)).ReturnsAsync(person);
        _mapperMock.Setup(x => x.Map<PersonDto>(person)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.CreatePerson(createPersonDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<PersonDto>>(result);
        var statusCodeResult = Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region UpdatePerson Tests

    [Fact]
    public async Task UpdatePerson_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthYear = 1990,
            Address = "123 Main St",
            Email = "john.doe@example.com",
            Phone = "123-456-7890",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(personDto)).Returns(person);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(person)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePerson_ReturnsBadRequest_WhenIdMismatch()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 2,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdatePerson_ReturnsNoContent_WithNullOptionalFields()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "Minimal",
            LastName = "Update",
            Role = PersonRole.Coach
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "Minimal",
            LastName = "Update",
            Role = PersonRole.Coach
        };

        _mapperMock.Setup(x => x.Map<Person>(personDto)).Returns(person);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(person)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePerson_ReturnsNoContent_WithRoleChange()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Admin
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Admin
        };

        _mapperMock.Setup(x => x.Map<Person>(personDto)).Returns(person);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(person)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePerson_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(personDto)).Returns(person);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(person)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task UpdatePerson_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var personDto = new PersonDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _mapperMock.Setup(x => x.Map<Person>(personDto)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.UpdatePerson(1, personDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region UpdatePersonContact Tests

    [Fact]
    public async Task UpdatePersonContact_ReturnsNoContent_WithValidData()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Address = "456 Updated St",
            Allergies = "Updated allergies",
            Email = "updated@example.com",
            Phone = "987-654-3210"
        };
        var existingPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var updatedPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Address = "456 Updated St",
            Allergies = "Updated allergies",
            Email = "updated@example.com",
            Phone = "987-654-3210",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(existingPerson);
        _mapperMock.Setup(x => x.Map(contactDto, existingPerson)).Returns(updatedPerson);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(updatedPerson)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePersonContact(1, contactDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsNotFound_WhenPersonNotFound()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Address = "New Address"
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(999)).ReturnsAsync((Person?)null);

        // Act
        var result = await _controller.UpdatePersonContact(999, contactDto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsNoContent_WithNullContactDto()
    {
        // Arrange
        var existingPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var updatedPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(existingPerson);
        _mapperMock.Setup(x => x.Map((UpdatePersonContactDto)null, existingPerson)).Returns(updatedPerson);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(updatedPerson)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePersonContact(1, null);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsNoContent_WithPartialUpdates()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Email = "newemail@example.com"
            // Only updating email, leaving others null
        };
        var existingPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Address = "Old Address",
            Role = PersonRole.Player
        };
        var updatedPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Address = "Old Address",
            Email = "newemail@example.com",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(existingPerson);
        _mapperMock.Setup(x => x.Map(contactDto, existingPerson)).Returns(updatedPerson);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(updatedPerson)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdatePersonContact(1, contactDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsInternalServerError_WhenServiceThrowsExceptionOnGet()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Address = "New Address"
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.UpdatePersonContact(1, contactDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsInternalServerError_WhenMapperThrowsException()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Address = "New Address"
        };
        var existingPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(existingPerson);
        _mapperMock.Setup(x => x.Map(contactDto, existingPerson)).Throws(new Exception("Mapping error"));

        // Act
        var result = await _controller.UpdatePersonContact(1, contactDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Mapping error", statusCodeResult.Value.ToString());
    }

    [Fact]
    public async Task UpdatePersonContact_ReturnsInternalServerError_WhenServiceThrowsExceptionOnUpdate()
    {
        // Arrange
        var contactDto = new UpdatePersonContactDto
        {
            Address = "New Address"
        };
        var existingPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Role = PersonRole.Player
        };
        var updatedPerson = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Address = "New Address",
            Role = PersonRole.Player
        };

        _personServiceMock.Setup(x => x.GetPersonByIdAsync(1)).ReturnsAsync(existingPerson);
        _mapperMock.Setup(x => x.Map(contactDto, existingPerson)).Returns(updatedPerson);
        _personServiceMock.Setup(x => x.UpdatePersonAsync(updatedPerson)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.UpdatePersonContact(1, contactDto);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    #endregion

    #region DeletePerson Tests

    [Fact]
    public async Task DeletePerson_ReturnsNoContent_WithValidId()
    {
        // Arrange
        var personId = 1;
        _personServiceMock.Setup(x => x.DeletePersonAsync(personId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeletePerson(personId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePerson_ReturnsNoContent_WithZeroId()
    {
        // Arrange
        var personId = 0;
        _personServiceMock.Setup(x => x.DeletePersonAsync(personId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeletePerson(personId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePerson_ReturnsNoContent_WithNegativeId()
    {
        // Arrange
        var personId = -1;
        _personServiceMock.Setup(x => x.DeletePersonAsync(personId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeletePerson(personId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePerson_ReturnsNoContent_WithMaxIntId()
    {
        // Arrange
        var personId = int.MaxValue;
        _personServiceMock.Setup(x => x.DeletePersonAsync(personId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeletePerson(personId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeletePerson_ReturnsInternalServerError_WhenServiceThrowsException()
    {
        // Arrange
        var personId = 1;
        _personServiceMock.Setup(x => x.DeletePersonAsync(personId)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.DeletePerson(personId);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        Assert.Contains("Internal server error: Database error", statusCodeResult.Value.ToString());
    }

    #endregion
}
       