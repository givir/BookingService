namespace BookingService.Booking.Application.Contracts.Exceptions;

public class ValidationException : Exception
{
    public string Message { get; set; } = "TEST";
}