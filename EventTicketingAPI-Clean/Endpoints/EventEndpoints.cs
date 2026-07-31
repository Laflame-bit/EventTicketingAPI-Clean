using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Endpoints;

public static class EventEndpoints
{
    public static void MapEventEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/events")
            .WithTags("Events");

        // Create Event
        group.MapPost("/create", async (
            CreateEventRequestDto request,
            IEventService eventService) =>
        {
            var response = await eventService.CreateEventAsync(request);

            if (!response.IsSuccess)
                return Results.BadRequest(response);

            return Results.Ok(response);
        });

        // Get Available Events
        group.MapGet("/available", async (
            IEventService eventService) =>
        {
            var response = await eventService.GetAvailableEventsAsync();

            return Results.Ok(response);
        });

        // Get Audit Log
        group.MapGet("/{eventId:guid}/audit-log", async (
            Guid eventId,
            IEventService eventService) =>
        {
            var response = await eventService.GetEventAuditLogAsync(eventId);

            if (!response.IsSuccess)
                return Results.NotFound(response);

            return Results.Ok(response);
        });
    }
}