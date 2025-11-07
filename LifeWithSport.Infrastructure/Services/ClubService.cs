using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class ClubService : IClubService
{
    private readonly IRepository<Club> _clubRepository;

    public ClubService(IRepository<Club> clubRepository)
    {
        _clubRepository = clubRepository;
    }

    public async Task<Club?> GetClubByIdAsync(int id)
    {
        return await _clubRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Club>> GetAllClubsAsync()
    {
        return await _clubRepository.GetAllAsync();
    }

    public async Task<Club> CreateClubAsync(Club club)
    {
        if (club == null)
        {
            throw new ArgumentNullException(nameof(club));
        }
        if (string.IsNullOrWhiteSpace(club.Name))
        {
            throw new ArgumentException("Club name cannot be null or empty.");
        }
        await _clubRepository.AddAsync(club);
        await _clubRepository.SaveChangesAsync();
        return club;
    }

    public async Task UpdateClubAsync(Club club)
    {
        if (club == null)
        {
            throw new ArgumentNullException(nameof(club));
        }
        await _clubRepository.UpdateAsync(club);
        await _clubRepository.SaveChangesAsync();
    }

    public async Task DeleteClubAsync(int id)
    {
        await _clubRepository.DeleteAsync(id);
        await _clubRepository.SaveChangesAsync();
    }
}