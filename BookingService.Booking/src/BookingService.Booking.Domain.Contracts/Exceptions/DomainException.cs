namespace BookingService.Booking.Domain.Contracts.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message = "DomainException. Неизвестная ошибка") : base(message){}
}