using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.WebAPI.Extensions;
using RoomBooking2.Domain.Entities.Rooms;
using RoomBooking2.WebAPI.Features.Rooms;
using RoomBooking2.Domain.Entities.Bookings;
using Microsoft.AspNetCore.Http.HttpResults;

namespace RoomBooking2.WebAPI.Features.Bookings.GetActiveBookings;

public static class GetActiveBookingsEndpoint
{
    public const string UrlPath = "/api/bookings";

    public static async ValueTask<Results<Ok<BookingEntity[]>, ProblemHttpResult>> GetActiveBookings(
        [FromQuery] Guid roomId,
        [FromQuery] DateOnly day,
        [FromServices] AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        RoomEntity? room = await dbContext.Rooms.AsNoTracking().FirstOrDefaultAsync(
            r => r.Id == roomId,
            cancellationToken
        );
        if(room is null)
        {
            return RoomErrors.NotFound(roomId).ToProblemHttpResult();
        }

        DateTimeOffset startTime = day.ToDateTime(new TimeOnly(0, 0, 0), DateTimeKind.Utc);
        DateTimeOffset endTime = day.AddDays(1).ToDateTime(new TimeOnly(0, 0, 0), DateTimeKind.Utc);
        BookingEntity[] bookings = await dbContext.Bookings.AsNoTracking().Where(
            b => !b.Cancelled && ((startTime <= b.StartTime && b.StartTime < endTime) || (startTime < b.EndTime && b.EndTime <= endTime))
        ).OrderBy(b => b.StartTime).ToArrayAsync(cancellationToken);
        return TypedResults.Ok(bookings);
    }
    public static void MapGetActiveBookingsEndpoint(this IEndpointRouteBuilder builder)
    {
        RouteHandlerBuilder route = builder.MapGet(UrlPath, GetActiveBookings);
        route.WithName(nameof(GetActiveBookings));
        route.Produces<BookingEntity[]>(StatusCodes.Status200OK);
        route.ProducesProblem(StatusCodes.Status404NotFound);
    }
}