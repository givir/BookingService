using BookingService.Booking.Application.Contracts.Commands;
using BookingService.Booking.Application.Contracts.Models;
using BookingService.Booking.Application.Contracts.Queries;
using BookingService.Booking.Domain.Contracts.Models;

namespace BookingService.Booking.Application.Contracts.Interfaces;

public interface IBookingsService
{
    Task<long> CreateAsync(CreateBookingCommand command);
    Task<BookingDto> GetByIdAsync(GetBookingByIdQuery query);
    Task CancelAsync(CancelBookingCommand command);
    Task<BookingDto[]> GetByFilterAsync(GetBookingsByFilterQuery query);
    Task<BookingStatus> GetStatusByIdAsync(GetBookingStatusByIdQuery query);
}