using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using RoomBooking2.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.WebAPI.Extensions;
using RoomBooking2.Domain.Entities.Bookings;
using Microsoft.AspNetCore.Http.HttpResults;

namespace RoomBooking2.WebAPI.Features.Bookings.CreateBooking;

public static class CreateBookingEndpoint
{
    public const string UrlPath = "/api/booking/new";

    public static async ValueTask<Results<Ok<BookingEntity>, ProblemHttpResult>> CreateBooking(
        [FromBody] CreateBookingRequest request,
        [FromServices] AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        BookingEntity booking = request.ToSource().Normalize();
        Error[] errors = booking.CheckValid().ToArray();
        if(errors.Length > 0)
        {
            return TypedResults.Problem(errors.ToValidationProblemDetails());
        }

        bool overlaps = await dbContext.Bookings.AsNoTracking().AnyAsync(AppDbContextRules.BookingOverlap(booking), cancellationToken);
        if(overlaps)
        {
            return TypedResults.Problem(AppDbContextRules.BookingOverlapError().ToProblemDetails(StatusCodes.Status409Conflict));
        }

        await dbContext.Bookings.AddAsync(booking, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return TypedResults.Ok(booking);
    }
    public static void MapCreateBookingEndpoint(this WebApplication app)
    {
        RouteHandlerBuilder route = app.MapPost(UrlPath, CreateBooking);
        route.WithName(nameof(CreateBooking));
        route.Produces<BookingEntity>(StatusCodes.Status200OK);
        route.ProducesProblem(StatusCodes.Status404NotFound);
        route.ProducesProblem(StatusCodes.Status409Conflict);
        route.ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity);
    }
}