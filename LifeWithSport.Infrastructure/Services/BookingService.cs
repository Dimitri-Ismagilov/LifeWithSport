using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LifeWithSport.Core.Interfaces;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly IRepository<Booking> _bookingRepository;
    private readonly IRepository<Facility> _facilityRepository;

    public BookingService(IRepository<Booking> bookingRepository, IRepository<Facility> facilityRepository)
    {
        _bookingRepository = bookingRepository;
        _facilityRepository = facilityRepository;
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        if (booking == null)
        {
            throw new ArgumentNullException(nameof(booking));
        }

        // Check for booking conflicts
        if (await HasBookingConflictAsync(booking.FacilityId, booking.StartTime, booking.EndTime))
        {
            throw new InvalidOperationException("Booking conflict detected. The facility is already booked for this time.");
        }

        await _bookingRepository.AddAsync(booking);
        await _bookingRepository.SaveChangesAsync();
        return booking;
    }

    public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
    {
        return await _bookingRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByFacilityAsync(int facilityId, DateTime from, DateTime to)
    {
        var allBookings = await _bookingRepository.GetAllAsync();
        return allBookings.Where(b =>
            b.FacilityId == facilityId &&
            b.StartTime >= from &&
            b.EndTime <= to);
    }

    public async Task<IEnumerable<Booking>> GetBookingsByTeamAsync(int teamId)
    {
        var allBookings = await _bookingRepository.GetAllAsync();
        return allBookings.Where(b => b.TeamId == teamId);
    }

    public async Task CancelBookingAsync(int bookingId)
    {
        await _bookingRepository.DeleteAsync(bookingId);
        await _bookingRepository.SaveChangesAsync();
    }

    public async Task<bool> HasBookingConflictAsync(int facilityId, DateTime start, DateTime end)
    {
        var allBookings = await _bookingRepository.GetAllAsync();
        return allBookings.Any(b =>
            b.FacilityId == facilityId &&
            ((start >= b.StartTime && start < b.EndTime) ||
             (end > b.StartTime && end <= b.EndTime) ||
             (start <= b.StartTime && end >= b.EndTime)));
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        return await _bookingRepository.GetByIdAsync(id);
    }
}