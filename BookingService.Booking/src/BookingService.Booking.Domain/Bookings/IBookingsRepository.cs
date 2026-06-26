using System.Threading.Channels;

namespace BookingService.Booking.Domain.Bookings;

public interface IBookingsRepository
{
    void Create(BookingAggregate aggregate);
    public ValueTask<BookingAggregate?> GetById(long id, CancellationToken cancellationToken = default);
    void Update(BookingAggregate aggregate);
    Task<BookingAggregate[]> GetByFilter(long? userId, long? resourceId, int page, int pageSize);
}