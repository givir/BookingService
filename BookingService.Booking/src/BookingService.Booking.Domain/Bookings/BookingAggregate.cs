using BookingService.Booking.Domain.Contracts.Exceptions;
using BookingService.Booking.Domain.Contracts.Models;

namespace BookingService.Booking.Domain.Bookings;

public class BookingAggregate
{
    public long Id {get; init; }
    public BookingStatus Status { get; set; }
    public long UserId { get; private set; }
    public long BookedResourceId { get; private set; }
    public DateOnly BookingStartDate { get; private set; }
    public DateOnly BookingEndDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    
    public Guid? CatalogRequestId { get; private set; }

    private BookingAggregate(long userId, long bookedResourceId, 
        DateOnly bookingStartDate ,DateOnly bookingEndDate)
    {
        Status = BookingStatus.AwaitsConfirmation;
        UserId = userId;
        BookedResourceId = bookedResourceId;
        BookingStartDate = bookingStartDate;
        BookingEndDate = bookingEndDate;
        CreatedAt = DateTimeOffset.Now;
    }

    public void Confirm()
    {
        if (Status == BookingStatus.Confirmed)
        {
            throw new DomainException("Бронирование уже подтвержено");
        }
        Status = BookingStatus.Confirmed;
    }
    
    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new DomainException("Бронирование уже отменено");
        }
        Status = BookingStatus.Cancelled;
    }
    
    public static BookingAggregate Initialize(long userId, long bookedResourceId, 
        DateOnly bookingStartDate ,DateOnly bookingEndDate)
    {
        if (userId <= 0)
        {
            throw new DomainException($"Некорректный идентификатор пользователя {userId}");
        }

        if (bookedResourceId <= 0)
        {
            throw new DomainException($"Некорректный идентификатор бронируемого ресурса {bookedResourceId}");
        }

        if (bookingStartDate <= DateOnly.FromDateTime(DateTime.Now))
        {
            throw new DomainException("Некорректная дата начала бронирования. Должная быть больше текущей даты");
        }

        if (bookingEndDate <= bookingStartDate)
        {
            throw new DomainException("Некорректная дата окончания бронирования. Должная быть больше даты начала бронировани");
        }
        
        return new BookingAggregate(userId, bookedResourceId, bookingStartDate, bookingEndDate);
    }

    public void SetCatalogRequestId(Guid catalogRequestId)
    {
        if (catalogRequestId == Guid.Empty)
            throw new DomainException("catalogRequestId имеет значение по умолчанию");

        if (CatalogRequestId != null)
            throw new DomainException("CatalogRequestId уже имеет значение");
        
        CatalogRequestId = catalogRequestId;
    }
}