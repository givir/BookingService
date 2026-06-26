namespace BookingService.Booking.Application.Contracts.Commands;

public class CancelBookingCommand
{
    public long BookedResourceId { get; set; }
}