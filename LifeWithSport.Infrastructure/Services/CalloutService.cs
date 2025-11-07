using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class CalloutService : ICalloutService
{
    private readonly IRepository<Callout> _calloutRepository;

    public CalloutService(IRepository<Callout> calloutRepository)
    {
        _calloutRepository = calloutRepository;
    }

    public async Task<Callout?> GetCalloutByIdAsync(int id)
    {
        return await _calloutRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Callout>> GetAllCalloutsAsync()
    {
        return await _calloutRepository.GetAllAsync();
    }

    public async Task<Callout> CreateCalloutAsync(Callout callout)
    {
        if (callout == null)
        {
            throw new ArgumentNullException(nameof(callout));
        }
        if (callout.BookingId <= 0)
        {
            throw new ArgumentException("Invalid booking ID.");
        }
        callout.SentAt = DateTime.UtcNow;
        await _calloutRepository.AddAsync(callout);
        await _calloutRepository.SaveChangesAsync();
        return callout;
    }

    public async Task UpdateCalloutAsync(Callout callout)
    {
        if (callout == null)
        {
            throw new ArgumentNullException(nameof(callout));
        }
        await _calloutRepository.UpdateAsync(callout);
        await _calloutRepository.SaveChangesAsync();
    }

    public async Task DeleteCalloutAsync(int id)
    {
        await _calloutRepository.DeleteAsync(id);
        await _calloutRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<Callout>> GetCalloutsByBookingAsync(int bookingId)
    {
        var allCallouts = await _calloutRepository.GetAllAsync();
        return allCallouts.Where(c => c.BookingId == bookingId);
    }

    public async Task SendCalloutAsync(int calloutId)
    {
        var callout = await _calloutRepository.GetByIdAsync(calloutId);
        if (callout != null)
        {
            callout.SentAt = DateTime.UtcNow;
            await _calloutRepository.UpdateAsync(callout);
            await _calloutRepository.SaveChangesAsync();
        }
    }
}