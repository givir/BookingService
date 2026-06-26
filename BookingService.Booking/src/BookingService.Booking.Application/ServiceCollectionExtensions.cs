using BookingService.Booking.Application.Contracts.Interfaces;
using BookingService.Booking.Application.Dates;
using BookingService.Booking.Application.Options;
using BookingService.Booking.Application.EventHandlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Rebus.Bus;
using Rebus.Config;
using RestEase;

namespace BookingService.Booking.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IBus>(ctx =>
            RestClient.For<IBus>(ctx.GetRequiredService<IHttpClientFactory>()
                .CreateClient(nameof(BookingCatalogRestOptions))));
        
        services.AddScoped<IBookingsService, BookingsService>();
        services.AddSingleton<ICurrentDateTimeProvider, DefaultCurrentDateTimeProvider>();
        services.AddRebusHandler<BookingJobConfirmedEventHandler>();
        services.AddRebusHandler<BookingJobDeniedEventHandler>();
        return services;
    }
}