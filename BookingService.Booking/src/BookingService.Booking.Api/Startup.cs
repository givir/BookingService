using BookingService.Booking.Api;
using BookingService.Booking.Application;
using BookingService.Booking.Application.Contracts.Exceptions;
using BookingService.Booking.Domain.Contracts.Exceptions;
using BookingService.Booking.Persistence;
using BookingService.Catalog.Async.Api.Contracts.Events;
using Hellang.Middleware.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Rebus.Bus;
using Rebus.Config;
using Rebus.Routing.TypeBased;
using Rebus.Serialization.Json;
using Serilog;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            //Отключение exceptionDetails
            options.IncludeExceptionDetails = (ctx, ex) => false;
            
            options.Map<DomainException>(exception => new ProblemDetails()
            {
                Status = StatusCodes.Status402PaymentRequired,
                Title = exception.Message,
                Detail = exception.StackTrace
                
            }
            );
            
            options.Map<ValidationException>(exception => new ProblemDetails()
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = exception.Message
                }
            );
        });
        services.AddApplication(Configuration);
        services.Configure<RebusRabbitMqOptions>(Configuration.GetSection("RebusRabbitMqOptions"));
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddDbContext<BookingsContext>(options => 
            options.UseNpgsql(Configuration.GetConnectionString("BookingsContext")));
        services.AddPersistence(Configuration.GetConnectionString("BookingsContext"));
        services.AddRebus((builder, ctx) =>
            builder.Transport(t =>
                    t.UseRabbitMq(ctx.GetRequiredService<IOptions<RebusRabbitMqOptions>>().Value.ConnectionString, "booking-service-booking-queue")
                        .DefaultQueueOptions(queue => queue.SetDurable(true))
                        .ExchangeNames("booking-service-booking-direct", "booking-service-topics"))
                .Serialization(s => s.UseSystemTextJson())
                .Logging(l => l.Serilog())
                .Routing(r => r.TypeBased()));
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, BookingsContext dbContext)
    {
        dbContext.Database.Migrate();
        
        app.UseProblemDetails();
        app.UseSwagger();
        app.UseSwaggerUI();
        
        app.UseSerilogRequestLogging();
        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
        app.ApplicationServices.GetRequiredService<IBus>().Subscribe<BookingJobConfirmed>();
        app.ApplicationServices.GetRequiredService<IBus>().Subscribe<BookingJobDenied>();
    }
}