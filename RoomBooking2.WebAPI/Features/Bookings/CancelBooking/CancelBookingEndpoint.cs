using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.WebAPI.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;
using RoomBooking2.Domain.Entities.Bookings;

namespace RoomBooking2.WebAPI.Features.Bookings.CancelBooking;

public static class CancelBookingEndpoint
{
    public const string UrlPath = "/api/booking/{id:guid}";

    public static async ValueTask<Results<NoContent, ProblemHttpResult>> CancelBooking(
        [FromRoute] Guid bookingId,
        [FromServices] AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        BookingEntity? booking = await dbContext.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);
        if(booking is null)
        {
            return TypedResults.Problem(BookingErrors.NotFound(bookingId).ToProblemDetails(StatusCodes.Status404NotFound));
        }

        booking.Cancelled = true;
        await dbContext.SaveChangesAsync(cancellationToken);
        return TypedResults.NoContent();
    }
    public static void MapCancelBookingEndpoint(this WebApplication app)
    {
        RouteHandlerBuilder route = app.MapPatch(UrlPath, CancelBooking);
        route.WithName(nameof(CancelBooking));
        route.Produces(StatusCodes.Status204NoContent);
        route.ProducesProblem(StatusCodes.Status404NotFound);
    }
}