using BookingService.Booking.Api.Contracts.Bookings.Dtos;

namespace BookingService.Booking.Api.Contracts.Bookings.Requests;

public class GetBookingsByFilterRequest
{
    public long UserId { get; set; }
    public long BookedResourceId { get; set; }
    public int? Page { get; set; }
    public int? Limit { get; set; }
}