

using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users")
            .WithTags("Users");

        // Register User
        group.MapPost("/register", async (
            RegisterUserRequestDto request,
            IUserService userService) =>
        {
            var response = await userService.RegisterUserAsync(request);

            if (!response.IsSuccess)
            {
                return Results.BadRequest(response);
            }

            return Results.Ok(response);
        });

        // Get User Tickets
        group.MapGet("/{userId:guid}/tickets", async (
            Guid userId,
            IUserService userService) =>
        {
            var response = await userService.GetUserTicketsAsync(userId);

            if (!response.IsSuccess)
            {
                return Results.NotFound(response);
            }

            return Results.Ok(response);
        });

        // Get All Users
        group.MapGet("/", async (
            IUserService userService) =>
        {
            var response = await userService.GetAllUsersAsync();

            return Results.Ok(response);
        });
    }
}