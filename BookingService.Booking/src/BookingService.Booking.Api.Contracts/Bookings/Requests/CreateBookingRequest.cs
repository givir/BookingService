using BookingService.Booking.Api.Contracts.Bookings.Dtos;
using BookingService.Booking.Domain.Contracts.Models;

namespace BookingService.Booking.Api.Contracts.Bookings.Requests;

public class CreateBookingRequest
{
    public long Id { get; init; }
    public BookingStatus Status { get; set; } = BookingStatus.AwaitsConfirmation;
    public long UserId { get; set; }
    public long BookedResourceId { get; set; }
    public DateOnly BookingStartDate { get; set; }
    public DateOnly BookingEndDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}