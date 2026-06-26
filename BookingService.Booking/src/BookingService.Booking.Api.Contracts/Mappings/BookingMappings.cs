using BookingService.Booking.Api.Contracts.Bookings.Dtos;
using BookingService.Booking.Application.Contracts.Models;

namespace BookingService.Booking.Api.Contracts.Mappings;

public static class BookingMappings
{
    public static BookingResponseDto MapToResponse(this BookingDto bookingDto)
    {
        return new BookingResponseDto()
        {
            Id = bookingDto.Id,
            Status = bookingDto.Status,
            UserId = bookingDto.UserId,
            BookedResourceId = bookingDto.BookedResourceId,
            BookingStartDate = bookingDto.BookingStartDate,
            BookingEndDate = bookingDto.BookingEndDate,
            CreatedAt = bookingDto.CreatedAt
        };
    }
}