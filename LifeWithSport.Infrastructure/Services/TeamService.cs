using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class TeamService : ITeamService
{
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<PersonTeam> _personTeamRepository;

    public TeamService(IRepository<Team> teamRepository, IRepository<PersonTeam> personTeamRepository)
    {
        _teamRepository = teamRepository;
        _personTeamRepository = personTeamRepository;
    }

    public async Task<Team?> GetTeamByIdAsync(int id)
    {
        return await _teamRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Team>> GetAllTeamsAsync()
    {
        return await _teamRepository.GetAllAsync();
    }

    public async Task<Team> CreateTeamAsync(Team team)
    {
        if (team == null)
        {
            throw new ArgumentNullException(nameof(team));
        }
        if (string.IsNullOrWhiteSpace(team.Name))
        {
            throw new ArgumentException("Team name cannot be null or empty.");
        }
        await _teamRepository.AddAsync(team);
        await _teamRepository.SaveChangesAsync();
        return team;
    }

    public async Task UpdateTeamAsync(Team team)
    {
        if (team == null)
        {
            throw new ArgumentNullException(nameof(team));
        }
        await _teamRepository.UpdateAsync(team);
        await _teamRepository.SaveChangesAsync();
    }

    public async Task DeleteTeamAsync(int id)
    {
        await _teamRepository.DeleteAsync(id);
        await _teamRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<Team>> GetTeamsByAgeGroupAsync(int ageGroupId)
    {
        var allTeams = await _teamRepository.GetAllAsync();
        return allTeams.Where(t => t.AgeGroupId == ageGroupId);
    }

    public async Task<IEnumerable<Person>> GetTeamMembersAsync(int teamId)
    {
        var personTeams = await _personTeamRepository.GetAllAsync();
        var teamMembers = personTeams.Where(pt => pt.TeamId == teamId).Select(pt => pt.Person).ToList();
        return teamMembers;
    }
}