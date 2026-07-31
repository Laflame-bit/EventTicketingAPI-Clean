using EventTicketingAPI_Clean.Models;

namespace EventTicketingAPI_Clean.Extensions;

using EventTicketingAPI_Clean.Data;
using EventTicketingAPI_Clean.Repository.Implementation;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Services.Implementation;
using EventTicketingAPI_Clean.Services.Interface;
using Microsoft.EntityFrameworkCore;



public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<TicketingDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Email Settings
        services.Configure<SmtpMail>(
            configuration.GetSection("SmtpMail"));

        // SMS Settings
        services.Configure<TelecomAbode>(
            configuration.GetSection("TelecomAbode"));

        services.Configure<Twilio>(
            configuration.GetSection("Twilio"));

        // HttpClient
        services.AddHttpClient();

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();

        // Services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ITicketService, TicketService>();

        services.AddScoped<IEmailService, EmailService>();

        // SMS Provider
        var smsProvider = configuration["SmsSettings:Provider"];

        if (smsProvider == "Twilio")
        {
            services.AddScoped<ISmsService, TwilioSmsService>();
        }
        else
        {
            services.AddScoped<ISmsService, TelecomAbodeSmsService>();
        }

        return services;
    }
}