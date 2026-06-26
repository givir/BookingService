using BookingService.Booking.Domain.Bookings;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Booking.Persistence;

public class BookingsRepository : IBookingsRepository
{
    private DbSet<BookingAggregate> _dbSet;

    public BookingsRepository(BookingsContext context)
    {
        _dbSet = context.Bookings;
    }
    
    public void Create(BookingAggregate aggregate)
    {
        _dbSet.Add(aggregate);
    }

    public async ValueTask<BookingAggregate?> GetById(long id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Update(BookingAggregate aggregate)
    {
        _dbSet.Attach(aggregate);
        _dbSet.Entry(aggregate).State = EntityState.Modified;
    }
    
    public async Task<BookingAggregate[]> GetByFilter(long? userId, long? resourceId, int page, int pageSize)
    {
        var query = _dbSet.AsQueryable();
            
        if (userId.HasValue && userId.Value != 0)
            query = query.Where(b => b.UserId == userId.Value);
                
        if (resourceId.HasValue && resourceId.Value != 0)
            query = query.Where(b => b.BookedResourceId == resourceId.Value);
                
        var skip = (page - 1) * pageSize;
            
        return await query 
            .OrderByDescending(b => b.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToArrayAsync();
    }
}