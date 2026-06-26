using BookingService.Booking.Domain;
using BookingService.Booking.Domain.Bookings;
using BookingService.Catalog.Async.Api.Contracts.Events;
using Rebus.Handlers;
using Serilog;

namespace BookingService.Booking.Application.EventHandlers;

public class BookingJobDeniedEventHandler : IHandleMessages<BookingJobDenied>
{
    private readonly IBookingsBackgroundQueries _bookingsBackgroundQueries;
    private readonly IUnitOfWork _unitOfWork;

    public BookingJobDeniedEventHandler(IBookingsBackgroundQueries bookingsBackgroundQueries, IUnitOfWork unitOfWork)
    {
        _bookingsBackgroundQueries = bookingsBackgroundQueries;
        _unitOfWork = unitOfWork;
    }
    public async Task Handle(BookingJobDenied message)
    {
        var booking = await _bookingsBackgroundQueries.GetBookingByRequestId(message.RequestId);
        if (booking == null)
        {
            Log.Warning($"BookingJobConfirmedEventHandler: Бронирование не найдено с RequestId:{message.RequestId}");
        }
        else
        {
            booking.Confirm();
            await _unitOfWork.CommitAsync(); 
        }
    }
}