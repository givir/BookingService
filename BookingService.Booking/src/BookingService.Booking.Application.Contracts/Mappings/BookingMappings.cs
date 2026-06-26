using BookingService.Booking.Application.Contracts.Models;
using BookingService.Booking.Domain.Bookings;

namespace BookingService.Booking.Application.Contracts.Mappings;

public static class BookingMappings
{
    public static BookingDto MapToDto(this BookingAggregate bookingAggregate)
    {
        return new BookingDto()
        {
            Id = bookingAggregate.Id,
            Status = bookingAggregate.Status,
            UserId = bookingAggregate.UserId,
            BookedResourceId = bookingAggregate.BookedResourceId,
            BookingStartDate = bookingAggregate.BookingStartDate,
            BookingEndDate = bookingAggregate.BookingEndDate,
            CreatedAt = bookingAggregate.CreatedAt
        };
    }
}