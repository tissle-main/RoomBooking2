using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.WebAPI.Extensions;
using RoomBooking2.Domain.Entities.Rooms;
using RoomBooking2.WebAPI.Features.Rooms;

namespace RoomBooking2.WebAPI.Features.Bookings.GetActiveBookings;

public static class GetActiveBookingsEndpoint
{
    public const string UrlPath = "/api/bookings";

    public static async ValueTask<> GetActiveBookings(
        [FromQuery] Guid roomId,
        [FromQuery] DateOnly day,
        [FromServices] AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        RoomEntity? room = await dbContext.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if(room is null)
        {
            return TypedResults.Problem(RoomErrors.NotFound(roomId).ToProblemDetails(StatusCodes.Status404NotFound));
        }

        DateTimeOffset startTime = day.ToDateTime(new TimeOnly(0, 0, 0), DateTimeKind.Utc);
        DateTimeOffset endTime = day.AddDays(1).ToDateTime(new TimeOnly(0, 0, 0), DateTimeKind.Utc);
        await dbContext.Bookings.AsNoTracking().AnyAsync(
            b => !b.Cancelled
                 && b.StartTime > startTime && b.EndTime > endTime
        );
    }
}