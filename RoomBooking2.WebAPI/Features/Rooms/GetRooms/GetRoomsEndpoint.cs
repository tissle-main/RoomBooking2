using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using RoomBooking2.WebAPI.Features.Rooms.Dtos;

namespace RoomBooking2.WebAPI.Features.Rooms.GetRooms;

public static class GetRoomsEndpoint
{
    public const string UrlPath = "/api/rooms";

    public static async ValueTask<Ok<RoomDto[]>> GetRooms(
        [FromServices] AppDbContext db,
        CancellationToken cancellationToken
    )
    {
        RoomDto[] rooms = await db.Rooms.AsNoTracking().Select(RoomDto.Projection).ToArrayAsync(cancellationToken);
        return TypedResults.Ok(rooms);
    }
    public static void MapGetRoomsEndpoint(this IEndpointRouteBuilder builder)
    {
        RouteHandlerBuilder route = builder.MapGet(UrlPath, GetRooms);
        route.WithName(nameof(GetRooms));
        route.Produces<Ok<RoomDto[]>>(StatusCodes.Status200OK);
    }
}