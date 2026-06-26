namespace BookingService.Booking.Application.Contracts.Commands;

public class CreateBookingCommand
{
    public long UserId { get; set; }
    public long BookedResourceId { get; set; }
    public DateOnly BookingStartDate { get; set; }
    public DateOnly BookingEndDate { get; set; }
}