namespace BookingService.Booking.Application.Contracts.Queries;

public class GetBookingsByFilterQuery
{
    public long? UserId { get; set; }
    public long? BookedResourceId { get; set; }
    public int? Page { get; set; }
    public int? Limit { get; set; }
}