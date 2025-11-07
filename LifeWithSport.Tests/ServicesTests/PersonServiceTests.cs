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

public class PersonServiceTests
{
    private readonly Mock<IRepository<Person>> _personRepositoryMock;
    private readonly PersonService _personService;
    private readonly List<Person> _testPersons;

    public PersonServiceTests()
    {
        _personRepositoryMock = new Mock<IRepository<Person>>();
        _personService = new PersonService(_personRepositoryMock.Object);
        _testPersons = TestDataFactory.GetPersons();
    }

    [Fact]
    public async Task GetAllPersonsAsync_ExistingPersons_ReturnsAllPersons()
    {
        // Arrange
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersons);

        // Act
        var result = await _personService.GetAllPersonsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(4, result.Count());
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllPersonsAsync_NoPersons_ReturnsEmptyList()
    {
        // Arrange
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Person>());

        // Act
        var result = await _personService.GetAllPersonsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetPersonByIdAsync_ExistingPerson_ReturnsPerson()
    {
        // Arrange
        var testPerson = _testPersons.First();
        _personRepositoryMock.Setup(x => x.GetByIdAsync(testPerson.Id)).ReturnsAsync(testPerson);

        // Act
        var result = await _personService.GetPersonByIdAsync(testPerson.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(testPerson.Id, result.Id);
        Assert.Equal(testPerson.FirstName, result.FirstName);
        _personRepositoryMock.Verify(x => x.GetByIdAsync(testPerson.Id), Times.Once);
    }

    [Fact]
    public async Task GetPersonByIdAsync_NonExistingPerson_ReturnsNull()
    {
        // Arrange
        _personRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Person)null);

        // Act
        var result = await _personService.GetPersonByIdAsync(999);

        // Assert
        Assert.Null(result);
        _personRepositoryMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetPersonsByRoleAsync_PlayerRole_ReturnsOnlyPlayers()
    {
        // Arrange
        var expectedPlayers = _testPersons.Where(p => p.Role == PersonRole.Player).ToList();
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersons);

        // Act
        var result = await _personService.GetPersonsByRoleAsync(PersonRole.Player);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.All(result, p => Assert.Equal(PersonRole.Player, p.Role));
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetPersonsByRoleAsync_CoachRole_ReturnsOnlyCoaches()
    {
        // Arrange
        var expectedCoaches = _testPersons.Where(p => p.Role == PersonRole.Coach).ToList();
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersons);

        // Act
        var result = await _personService.GetPersonsByRoleAsync(PersonRole.Coach);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(PersonRole.Coach, result.First().Role);
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetPersonsByRoleAsync_SportManagerRole_ReturnsOnlySportManagers()
    {
        // Arrange
        var expectedManagers = _testPersons.Where(p => p.Role == PersonRole.SportManager).ToList();
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersons);

        // Act
        var result = await _personService.GetPersonsByRoleAsync(PersonRole.SportManager);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(PersonRole.SportManager, result.First().Role);
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetPersonsByRoleAsync_AdminRole_ReturnsEmptyList()
    {
        // Arrange
        _personRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(_testPersons);

        // Act
        var result = await _personService.GetPersonsByRoleAsync(PersonRole.Admin);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _personRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreatePersonAsync_ValidPerson_ReturnsCreatedPerson()
    {
        // Arrange
        var newPerson = new Person
        {
            FirstName = "Karin",
            LastName = "Persson",
            BirthYear = 2006,
            Email = "karin.persson@email.com",
            Role = PersonRole.Player
        };
        _personRepositoryMock.Setup(x => x.AddAsync(newPerson)).Returns(Task.CompletedTask);
        _personRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _personService.CreatePersonAsync(newPerson);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Karin", result.FirstName);
        Assert.Equal("Persson", result.LastName);
        _personRepositoryMock.Verify(x => x.AddAsync(newPerson), Times.Once);
        _personRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreatePersonAsync_NullPerson_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _personService.CreatePersonAsync(null));
    }

    [Fact]
    public async Task CreatePersonAsync_PersonWithEmptyFirstName_ThrowsArgumentException()
    {
        // Arrange
        var invalidPerson = new Person { FirstName = "", LastName = "Test" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(invalidPerson));
    }

    [Fact]
    public async Task CreatePersonAsync_PersonWithNullFirstName_ThrowsArgumentException()
    {
        // Arrange
        var invalidPerson = new Person { FirstName = null, LastName = "Test" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(invalidPerson));
    }

    [Fact]
    public async Task CreatePersonAsync_PersonWithEmptyLastName_ThrowsArgumentException()
    {
        // Arrange
        var invalidPerson = new Person { FirstName = "Test", LastName = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(invalidPerson));
    }

    [Fact]
    public async Task CreatePersonAsync_PersonWithNullLastName_ThrowsArgumentException()
    {
        // Arrange
        var invalidPerson = new Person { FirstName = "Test", LastName = null };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _personService.CreatePersonAsync(invalidPerson));
    }

    [Fact]
    public async Task UpdatePersonAsync_ValidPerson_UpdatesSuccessfully()
    {
        // Arrange
        var existingPerson = _testPersons.First();
        var updatedPerson = new Person
        {
            Id = existingPerson.Id,
            FirstName = "Updated Erik",
            LastName = existingPerson.LastName,
            Email = existingPerson.Email,
            Role = existingPerson.Role
        };
        _personRepositoryMock.Setup(x => x.UpdateAsync(updatedPerson)).Returns(Task.CompletedTask);
        _personRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _personService.UpdatePersonAsync(updatedPerson);

        // Assert
        _personRepositoryMock.Verify(x => x.UpdateAsync(updatedPerson), Times.Once);
        _personRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdatePersonAsync_NullPerson_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _personService.UpdatePersonAsync(null));
    }

    [Fact]
    public async Task DeletePersonAsync_ExistingPerson_DeletesSuccessfully()
    {
        // Arrange
        var personId = 1;
        _personRepositoryMock.Setup(x => x.DeleteAsync(personId)).Returns(Task.CompletedTask);
        _personRepositoryMock.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        await _personService.DeletePersonAsync(personId);

        // Assert
        _personRepositoryMock.Verify(x => x.DeleteAsync(personId), Times.Once);
        _personRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}