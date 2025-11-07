using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Core.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(Booking booking);
    Task<IEnumerable<Booking>> GetAllBookingsAsync();
    Task<IEnumerable<Booking>> GetBookingsByFacilityAsync(int facilityId, DateTime from, DateTime to);
    Task<IEnumerable<Booking>> GetBookingsByTeamAsync(int teamId);
    Task CancelBookingAsync(int bookingId);
    Task<bool> HasBookingConflictAsync(int facilityId, DateTime start, DateTime end);
    Task<Booking?> GetBookingByIdAsync(int id);
}