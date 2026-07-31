using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Endpoints;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/tickets")
            .WithTags("Tickets");

        // Book Ticket
        group.MapPost("/book", async (
            BookTicketRequestDto request,
            ITicketService ticketService) =>
        {
            var response = await ticketService.BookTicketAsync(request);

            if (!response.IsSuccess)
                return Results.BadRequest(response);

            return Results.Ok(response);
        });

        // Transfer Ticket
        group.MapPost("/transfer", async (
            TransferTicketRequestDto request,
            ITicketService ticketService) =>
        {
            var response = await ticketService.TransferTicketAsync(request);

            if (!response.IsSuccess)
                return Results.BadRequest(response);

            return Results.Ok(response);
        });

        // Cancel Ticket
        group.MapPost("/cancel", async (
            CancelTicketRequestDto request,
            ITicketService ticketService) =>
        {
            var response = await ticketService.CancelTicketAsync(request);

            if (!response.IsSuccess)
                return Results.BadRequest(response);

            return Results.Ok(response);
        });
    }
}