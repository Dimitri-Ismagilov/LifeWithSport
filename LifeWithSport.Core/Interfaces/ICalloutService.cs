using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface ICalloutService
{
    Task<Callout?> GetCalloutByIdAsync(int id);
    Task<IEnumerable<Callout>> GetAllCalloutsAsync();
    Task<Callout> CreateCalloutAsync(Callout callout);
    Task UpdateCalloutAsync(Callout callout);
    Task DeleteCalloutAsync(int id);
    Task<IEnumerable<Callout>> GetCalloutsByBookingAsync(int bookingId);
    Task SendCalloutAsync(int calloutId);
}