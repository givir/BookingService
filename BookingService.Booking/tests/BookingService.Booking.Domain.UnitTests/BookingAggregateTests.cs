using BookingService.Booking.Domain.Bookings;
using BookingService.Booking.Domain.Contracts.Exceptions;
using BookingService.Booking.Domain.Contracts.Models;

namespace BookingService.Booking.Domain.UnitTests;

public class BookingAggregateTests
{
    [Fact]
    public void Initialize_valid_all_variables()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2);

        var booking = BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate);

        Assert.NotNull(booking);
        Assert.Equal(userId, booking.UserId);
        Assert.Equal(bookedResourceId, booking.BookedResourceId);
        Assert.Equal(bookingStartDate, booking.BookingStartDate);
        Assert.Equal(bookingEndDate, booking.BookingEndDate);
    }
    
    [Fact]
    public void Initialize_invalid_only_userId_rest_variables_valid_throws_DE()
    {
        long userId = -1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2);
        
        Assert.Throws<DomainException>(() => BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate));
    }
    
    [Fact]
    public void Initialize_invalid_only_bookedResourceId_rest_variables_valid_throws_DE()
    {
        long userId = 1;
        long bookedResourceId = -2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2);
        
        Assert.Throws<DomainException>(() => BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate));
    }
    
    [Fact]
    public void Initialize_invalid_only_bookingStartDate_rest_variables_valid_throws_DE()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2);
        
        Assert.Throws<DomainException>(() => BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate));
    }
    
    [Fact]
    public void Initialize_invalid_only_bookingEndDate_rest_variables_valid_throws_DE()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-2);
        
        Assert.Throws<DomainException>(() => BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate));
    }
    
    [Fact]
    public void Confirm_bookingStatus_not_Confirmed()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2); 
        var booking = BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate);
        
        booking.Confirm();
        
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }
    
    [Fact]
    public void Confirm_bookingStatus_already_Confirmed_throws_DE()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2); 
        var booking = BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate);
        
        booking.Confirm();
        
        Assert.Throws<DomainException>(() => booking.Confirm());
    }
    
    [Fact]
    public void Cancel_bookingStatus_not_Cancelled()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2); 
        var booking = BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate);
        
        booking.Cancel();
        
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }
    
    [Fact]
    public void Cancel_bookingStatus_already_Cancelled_throws_DE()
    {
        long userId = 1;
        long bookedResourceId = 2;
        DateOnly bookingStartDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
        DateOnly bookingEndDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(2); 
        var booking = BookingAggregate.Initialize(userId, bookedResourceId, bookingStartDate, bookingEndDate);
        
        booking.Cancel();
        
        Assert.Throws<DomainException>(() => booking.Cancel());
    }
}