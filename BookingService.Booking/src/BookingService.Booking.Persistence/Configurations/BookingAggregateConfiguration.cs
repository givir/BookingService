using BookingService.Booking.Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Booking.Persistence.Configurations;

public class BookingAggregateConfiguration : IEntityTypeConfiguration<BookingAggregate>
{
    public void Configure(EntityTypeBuilder<BookingAggregate> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("bigint");
        
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnType("int");
        
        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .HasColumnType("bigint");
        
        builder.Property(x => x.BookedResourceId)
            .HasColumnName("resource_id")
            .HasColumnType("bigint");
        
        builder.Property(x => x.BookingStartDate)
            .HasColumnName("start_date")
            .HasColumnType("date");
        
        builder.Property(x => x.BookingEndDate)
            .HasColumnName("end_date")
            .HasColumnType("date");
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at_date_time")
            .HasColumnType("timestamptz");
        
        builder.Property(x => x.CatalogRequestId)
            .HasColumnName("catalog_request_id")
            .HasColumnType("uuid")
            .IsRequired(false);
    }
}