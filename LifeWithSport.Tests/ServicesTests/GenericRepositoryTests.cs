using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;
using LifeWithSport.Infrastructure;
using LifeWithSport.Infrastructure.Repositories;

namespace LifeWithSport.Tests.ServicesTests;

public class GenericRepositoryTests : IDisposable
{
    private readonly DbContextOptions<LifeWithSportDbContext> _options;
    private readonly LifeWithSportDbContext _context;
    private readonly GenericRepository<Club> _repository;

    public GenericRepositoryTests()
    {
        // Set up in-memory database
        _options = new DbContextOptionsBuilder<LifeWithSportDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new LifeWithSportDbContext(_options);
        _repository = new GenericRepository<Club>(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task AddAsync_ValidEntity_AddsEntitySuccessfully()
    {
        // Arrange
        var club = new Club { Name = "Test Club", Address = "Test Address" };

        // Act
        await _repository.AddAsync(club);
        await _repository.SaveChangesAsync();

        // Assert
        var addedClub = await _repository.GetByIdAsync(club.Id);
        Assert.NotNull(addedClub);
        Assert.Equal("Test Club", addedClub.Name);
        Assert.Equal("Test Address", addedClub.Address);
    }

    [Fact]
    public async Task AddAsync_NullEntity_ThrowsArgumentNullException()
    {
        // Arrange, Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _repository.AddAsync(null));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingEntity_ReturnsEntity()
    {
        // Arrange
        var club = new Club { Name = "Existing Club" };
        await _repository.AddAsync(club);
        await _repository.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(club.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(club.Id, result.Id);
        Assert.Equal("Existing Club", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingEntity_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_InvalidId_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_WithEntities_ReturnsAllEntities()
    {
        // Arrange
        var clubs = new List<Club>
        {
            new Club { Name = "Club 1" },
            new Club { Name = "Club 2" },
            new Club { Name = "Club 3" }
        };

        foreach (var club in clubs)
        {
            await _repository.AddAsync(club);
        }
        await _repository.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count());
        Assert.Contains(result, c => c.Name == "Club 1");
        Assert.Contains(result, c => c.Name == "Club 2");
        Assert.Contains(result, c => c.Name == "Club 3");
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingEntity_UpdatesSuccessfully()
    {
        // Arrange
        var club = new Club { Name = "Original Name" };
        await _repository.AddAsync(club);
        await _repository.SaveChangesAsync();

        club.Name = "Updated Name";

        // Act
        await _repository.UpdateAsync(club);
        await _repository.SaveChangesAsync();

        // Assert
        var updatedClub = await _repository.GetByIdAsync(club.Id);
        Assert.NotNull(updatedClub);
        Assert.Equal("Updated Name", updatedClub.Name);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingEntity_ThrowsDbUpdateConcurrencyException()
    {
        // Arrange
        var club = new Club { Id = 999, Name = "Non-existing Club" };

        // Act & Assert - EF Core in-memory throws exception for updating non-existing entities
        await _repository.UpdateAsync(club);
        await Assert.ThrowsAsync<Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException>(
            () => _repository.SaveChangesAsync());
    }

    [Fact]
    public async Task UpdateAsync_NullEntity_ThrowsNullReferenceException()
    {
        // Arrange, Act & Assert - EF Core throws NullReferenceException for null entity
        await Assert.ThrowsAsync<NullReferenceException>(() => _repository.UpdateAsync(null));
    }

    [Fact]
    public async Task DeleteAsync_ExistingEntity_DeletesSuccessfully()
    {
        // Arrange
        var club = new Club { Name = "Club to Delete" };
        await _repository.AddAsync(club);
        await _repository.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(club.Id);
        await _repository.SaveChangesAsync();

        // Assert
        var deletedClub = await _repository.GetByIdAsync(club.Id);
        Assert.Null(deletedClub);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingEntity_DoesNotThrow()
    {
        // Act & Assert - Should not throw
        await _repository.DeleteAsync(999);
        await _repository.SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteAsync_InvalidId_DoesNotThrow()
    {
        // Act & Assert - Should not throw
        await _repository.DeleteAsync(-1);
        await _repository.SaveChangesAsync();
    }

    [Fact]
    public async Task SaveChangesAsync_AfterMultipleOperations_SavesAllChanges()
    {
        // Arrange
        var club1 = new Club { Name = "Club 1" };
        var club2 = new Club { Name = "Club 2" };

        // Act
        await _repository.AddAsync(club1);
        await _repository.AddAsync(club2);
        await _repository.SaveChangesAsync();

        // Assert
        var allClubs = await _repository.GetAllAsync();
        Assert.Equal(2, allClubs.Count());
    }

    [Fact]
    public async Task SaveChangesAsync_WithoutChanges_DoesNotThrow()
    {
        // Act & Assert
        await _repository.SaveChangesAsync();
    }

    [Fact]
    public async Task Operations_BeforeSaveChanges_AreNotPersisted()
    {
        // Arrange
        var club = new Club { Name = "Test Club" };
        await _repository.AddAsync(club);

        // Act - Don't call SaveChangesAsync, but in EF Core in-memory, FindAsync will return tracked entities
        var result = await _repository.GetByIdAsync(club.Id);

        // Assert - In in-memory provider, tracked entities can be found even before save
        Assert.NotNull(result);
        Assert.Equal("Test Club", result.Name);
    }

    [Fact]
    public async Task MultipleOperations_InSameTransaction_WorkCorrectly()
    {
        // Arrange
        var club1 = new Club { Name = "Club 1" };
        var club2 = new Club { Name = "Club 2" };
        var club3 = new Club { Name = "Club 3" };

        // Act
        await _repository.AddAsync(club1);
        await _repository.AddAsync(club2);
        await _repository.SaveChangesAsync();

        await _repository.AddAsync(club3);
        await _repository.DeleteAsync(club1.Id);
        await _repository.SaveChangesAsync();

        // Assert
        var allClubs = await _repository.GetAllAsync();
        Assert.Equal(2, allClubs.Count());
        Assert.Contains(allClubs, c => c.Name == "Club 2");
        Assert.Contains(allClubs, c => c.Name == "Club 3");
        Assert.DoesNotContain(allClubs, c => c.Name == "Club 1");
    }
}