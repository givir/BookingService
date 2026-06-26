using BookingService.Booking.Application.Contracts.Commands;
using BookingService.Booking.Application.Contracts.Interfaces;
using BookingService.Booking.Application.Contracts.Models;
using BookingService.Booking.Application.Contracts.Queries;
using BookingService.Booking.Domain;
using BookingService.Booking.Domain.Bookings;
using BookingService.Booking.Domain.Contracts.Exceptions;
using BookingService.Booking.Domain.Contracts.Models;
using BookingService.Booking.Application.Contracts.Mappings;
using BookingService.Catalog.Api.Contracts.BookingJobs.Commands;
using BookingService.Catalog.Async.Api.Contracts.Requests;
using Rebus.Bus;

namespace BookingService.Booking.Application;

public class BookingsService : IBookingsService
{
    public IUnitOfWork _unitOfWork;
    public IBus _busController;
    
    public BookingsService(IUnitOfWork unitOfWork, IBus busController)
    {
        _unitOfWork = unitOfWork;
        _busController = busController;
    }
    public async Task<long> CreateAsync(CreateBookingCommand command)
    {
        var bookingAggregate = BookingAggregate
            .Initialize(command.UserId, command.BookedResourceId, command.BookingStartDate, command.BookingEndDate);
        var catalogRequestId = Guid.NewGuid();
        bookingAggregate.SetCatalogRequestId(catalogRequestId);
        var createBookingJobRequest = new CreateBookingJobRequest
        {
            RequestId = bookingAggregate.CatalogRequestId.Value,
            ResourceId = bookingAggregate.BookedResourceId,
            StartDate = bookingAggregate.BookingStartDate,
            EndDate = bookingAggregate.BookingEndDate,
            EventId = Guid.NewGuid()
        };
        
        await _busController.Publish(createBookingJobRequest);
        
        _unitOfWork.BookingsRepository
            .Create(bookingAggregate);
        await _unitOfWork.CommitAsync();
        return bookingAggregate.Id;
    }

    public async Task<BookingDto> GetByIdAsync(GetBookingByIdQuery query)
    {
        var bookingAggregate = await _unitOfWork.BookingsRepository.GetById(query.Id);
        if (bookingAggregate == null)
            throw new DomainException("Booking not found");
        return new BookingDto()
        {
            Status = bookingAggregate.Status,
            UserId = bookingAggregate.UserId,
            BookedResourceId = bookingAggregate.BookedResourceId,
            BookingStartDate = bookingAggregate.BookingStartDate,
            BookingEndDate = bookingAggregate.BookingEndDate,
            CreatedAt = bookingAggregate.CreatedAt
        };
    }

    public async Task CancelAsync(CancelBookingCommand command)
    {
        var bookingAggregate = await _unitOfWork.BookingsRepository.GetById(command.BookedResourceId);
        if (bookingAggregate == null)
            throw new DomainException("Booking not found");
        if (bookingAggregate.CatalogRequestId.HasValue)
        {
            var cancelBookingJobByRequestIdCommand = new CancelBookingJobByRequestIdRequest
            {
                RequestId = bookingAggregate.CatalogRequestId.Value,
                EventId = Guid.NewGuid()
            };
            await _busController.Publish(cancelBookingJobByRequestIdCommand);
        }
        
        bookingAggregate.Cancel();
        await _unitOfWork.CommitAsync();
    }

    public async Task<BookingDto[]> GetByFilterAsync(GetBookingsByFilterQuery query)
    {
        int page = 1;
        if (query.Page.HasValue)
        {
            page = query.Page.Value <= 0 ? 
                query.Page.Value : 1;
        }

        int limit = 25;
        if (query.Limit.HasValue)
        {
            limit =query.Limit.Value <= 0 ? 
                query.Limit.Value : 25;    
        }
        var bookingAggregates = await _unitOfWork.BookingsRepository.GetByFilter(query.UserId, query.BookedResourceId, page, limit);
        var bookingDtos = bookingAggregates.Select(booking => booking.MapToDto()).ToArray();
        return bookingDtos;
    }

    public async Task<BookingStatus> GetStatusByIdAsync(GetBookingStatusByIdQuery query)
    {
        var bookingAggregate = await _unitOfWork.BookingsRepository.GetById(query.Id);
        if (bookingAggregate == null)
            throw new DomainException("Booking not found");
        return bookingAggregate.Status;
    }
}