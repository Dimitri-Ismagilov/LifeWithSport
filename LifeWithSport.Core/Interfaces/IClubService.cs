using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface IClubService
{
    Task<Club?> GetClubByIdAsync(int id);
    Task<IEnumerable<Club>> GetAllClubsAsync();
    Task<Club> CreateClubAsync(Club club);
    Task UpdateClubAsync(Club club);
    Task DeleteClubAsync(int id);
}