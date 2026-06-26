using BookingService.Booking.Application.Contracts.Models;
using BookingService.Booking.Domain.Contracts.Models;

namespace BookingService.Booking.Api.Contracts.Bookings.Dtos;

public class BookingResponseDto
{
    public long Id { get; init; }
    public BookingStatus Status { get; set; } = BookingStatus.AwaitsConfirmation;
    public long UserId { get; set; }
    public long BookedResourceId { get; set; }
    public DateOnly BookingStartDate { get; set; }
    public DateOnly BookingEndDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}