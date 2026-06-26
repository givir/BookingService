using BookingService.Booking.Domain.Bookings;
using BookingService.Booking.Domain.Contracts.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Booking.Persistence;

public class BookingsBackgroundQueries : IBookingsBackgroundQueries
{
    private readonly BookingsContext _dbContext;

    public BookingsBackgroundQueries(BookingsContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<BookingAggregate?> GetBookingByRequestId(Guid requestId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Bookings
            .FirstOrDefaultAsync(x => x.CatalogRequestId == requestId, cancellationToken);
        
    }
}