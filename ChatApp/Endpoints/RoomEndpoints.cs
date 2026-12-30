using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ChatApp.Client.Contracts.Rooms;
using ChatApp.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Endpoints;

public static class RoomEndpoints
{
    public static IEndpointRouteBuilder MapRoomEndpoints(this IEndpointRouteBuilder app)
    {
        // La API devuelve sus propios codigos de estado, sin la pagina HTML de error
        var group = app.MapGroup("/api/rooms")
            .RequireAuthorization()
            .WithMetadata(new SkipStatusCodePagesAttribute());

        group.MapGet("/", GetRoomsAsync);
        group.MapPost("/", CreateRoomAsync);
        group.MapPost("/{roomId:guid}/join", JoinRoomAsync);

        return app;
    }

    private static async Task<Ok<List<RoomDto>>> GetRoomsAsync(
        ClaimsPrincipal user, RoomService rooms, CancellationToken cancellationToken)
    {
        return TypedResults.Ok(await rooms.GetRoomsAsync(GetUserId(user), cancellationToken));
    }

    private static async Task<Results<Created<RoomDto>, ValidationProblem>> CreateRoomAsync(
        CreateRoomRequest request, ClaimsPrincipal user, RoomService rooms, CancellationToken cancellationToken)
    {
        request.Name = request.Name?.Trim() ?? "";

        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, validateAllProperties: true))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Name)] = [.. errors.Select(e => e.ErrorMessage!)]
            });
        }

        var room = await rooms.CreateAsync(GetUserId(user), request.Name, cancellationToken);
        return TypedResults.Created($"/api/rooms/{room.Id}", room);
    }

    private static async Task<Results<NoContent, NotFound>> JoinRoomAsync(
        Guid roomId, ClaimsPrincipal user, RoomService rooms, CancellationToken cancellationToken)
    {
        var joined = await rooms.JoinAsync(GetUserId(user), roomId, cancellationToken);
        return joined ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    // El id del usuario sale siempre de la cookie, nunca del cuerpo de la peticion
    private static string GetUserId(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
