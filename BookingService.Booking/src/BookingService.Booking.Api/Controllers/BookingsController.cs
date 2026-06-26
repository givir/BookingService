using BookingService.Booking.Api.Contracts.Bookings;
using BookingService.Booking.Api.Contracts.Bookings.Dtos;
using BookingService.Booking.Api.Contracts.Bookings.Requests;
using BookingService.Booking.Api.Contracts.Mappings;
using BookingService.Booking.Application.Contracts.Commands;
using BookingService.Booking.Application.Contracts.Interfaces;
using BookingService.Booking.Application.Contracts.Queries;
using BookingService.Booking.Domain.Contracts.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Booking.Api.Controllers;

[Route("api/test")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly IBookingsService _bookingsService;

    public BookingsController(IBookingsService bookingsService)
    {
        _bookingsService = bookingsService;
    }

    [HttpPost]
    [Route(WebRoutes.Create)]
    public async Task<long> Create([FromQuery] long userId, 
        [FromQuery] long bookedResourceId,
        [FromQuery] DateOnly bookingStartDate,
        [FromQuery] DateOnly bookingEndDate)
    { 
        var command = new CreateBookingCommand() 
        {
            UserId = userId,
            BookedResourceId = bookedResourceId,
            BookingStartDate = bookingStartDate,
            BookingEndDate = bookingEndDate,
        };
        var bookingId = await _bookingsService.CreateAsync(command);
        return bookingId;
    }
    

    [HttpPost]
    [Route(WebRoutes.GetByFilter)]
    public async Task<BookingResponseDto[]> GetByFilter([FromBody] GetBookingsByFilterRequest request)
    {
        var query = new GetBookingsByFilterQuery()
        {
            UserId = request.UserId,
            BookedResourceId = request.BookedResourceId,
            Page = request.Page,
            Limit = request.Limit
        };
        var bookings = await _bookingsService.GetByFilterAsync(query);
        var response = bookings
            .Select(bookings => bookings.MapToResponse())
            .ToArray();
        return response;
        
    }

    
    [HttpPost]
    [Route(WebRoutes.Cancel)]
    public async Task<IActionResult> Cancel([FromRoute] long id)
    {
        var command = new CancelBookingCommand()
        {
            BookedResourceId = id
        };
        try
        {
            await _bookingsService.CancelAsync(command);
        }
        catch (DomainException e)
        {
            return BadRequest(e.Message);
        }

        return Ok();
    }
    
    
    [HttpPost]
    [Route(WebRoutes.GetById)]
    public async Task<BookingResponseDto> GetById([FromRoute] long id)
    {
        var query = new GetBookingByIdQuery()
        {
            Id = id
        };
        
        var booking = await _bookingsService.GetByIdAsync(query);
        
        var response = booking.MapToResponse();
        return response;
    }
    
    [HttpPost]
    [Route(WebRoutes.GetStatusById)]
    public async Task<Enum> GetStatusById([FromRoute] long id)
    {
        var query = new GetBookingStatusByIdQuery()
        {
            Id = id
        };
        
        var bookingStatus = await _bookingsService.GetStatusByIdAsync(query);

        return bookingStatus;
    }

}