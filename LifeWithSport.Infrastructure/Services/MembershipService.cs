using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class MembershipService : IMembershipService
{
    private readonly IRepository<Membership> _membershipRepository;

    public MembershipService(IRepository<Membership> membershipRepository)
    {
        _membershipRepository = membershipRepository;
    }

    public async Task<Membership?> GetMembershipByIdAsync(int id)
    {
        return await _membershipRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Membership>> GetAllMembershipsAsync()
    {
        return await _membershipRepository.GetAllAsync();
    }

    public async Task<Membership> CreateMembershipAsync(Membership membership)
    {
        if (membership == null)
        {
            throw new ArgumentNullException(nameof(membership));
        }
        if (membership.Amount <= 0)
        {
            throw new ArgumentException("Membership amount must be positive.");
        }
        await _membershipRepository.AddAsync(membership);
        await _membershipRepository.SaveChangesAsync();
        return membership;
    }

    public async Task UpdateMembershipAsync(Membership membership)
    {
        if (membership == null)
        {
            throw new ArgumentNullException(nameof(membership));
        }
        await _membershipRepository.UpdateAsync(membership);
        await _membershipRepository.SaveChangesAsync();
    }

    public async Task DeleteMembershipAsync(int id)
    {
        await _membershipRepository.DeleteAsync(id);
        await _membershipRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<Membership>> GetMembershipsByPersonAsync(int personId)
    {
        var allMemberships = await _membershipRepository.GetAllAsync();
        return allMemberships.Where(m => m.PersonId == personId);
    }

    public async Task<IEnumerable<Membership>> GetMembershipsByClubAsync(int clubId)
    {
        var allMemberships = await _membershipRepository.GetAllAsync();
        return allMemberships.Where(m => m.ClubId == clubId);
    }
}