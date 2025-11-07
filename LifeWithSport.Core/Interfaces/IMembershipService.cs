using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface IMembershipService
{
    Task<Membership?> GetMembershipByIdAsync(int id);
    Task<IEnumerable<Membership>> GetAllMembershipsAsync();
    Task<Membership> CreateMembershipAsync(Membership membership);
    Task UpdateMembershipAsync(Membership membership);
    Task DeleteMembershipAsync(int id);
    Task<IEnumerable<Membership>> GetMembershipsByPersonAsync(int personId);
    Task<IEnumerable<Membership>> GetMembershipsByClubAsync(int clubId);
}