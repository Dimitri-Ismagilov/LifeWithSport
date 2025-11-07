using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface ITeamService
{
    Task<Team?> GetTeamByIdAsync(int id);
    Task<IEnumerable<Team>> GetAllTeamsAsync();
    Task<Team> CreateTeamAsync(Team team);
    Task UpdateTeamAsync(Team team);
    Task DeleteTeamAsync(int id);
    Task<IEnumerable<Team>> GetTeamsByAgeGroupAsync(int ageGroupId);
    Task<IEnumerable<Person>> GetTeamMembersAsync(int teamId);
}