using RoomBooking2.Domain;
using Microsoft.AspNetCore.Mvc;
using RoomBooking2.Domain.Rules;
using RoomBooking2.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.WebAPI.Extensions;
using RoomBooking2.Domain.Entities.Rooms;
using RoomBooking2.WebAPI.Features.Rooms;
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
        Error[] errors = booking.Validate().ToArray();
        if(errors.Length > 0)
        {
            return errors.ToProblemHttpResult();
        }

        RoomEntity? room = await dbContext.Rooms.AsNoTracking().FirstOrDefaultAsync(
            r => r.Id == booking.RoomId,
            cancellationToken
        );
        if(room is null)
        {
            return RoomErrors.NotFound(booking.RoomId).ToProblemHttpResult();
        }

        Error? error = await dbContext.CheckBookingNotOverlapAsync(booking, cancellationToken);
        if(error is not null)
        {
            return error.ToProblemHttpResult();
        }

        await dbContext.Bookings.AddAsync(booking, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return TypedResults.Ok(booking);
    }
    public static void MapCreateBookingEndpoint(this IEndpointRouteBuilder builder)
    {
        RouteHandlerBuilder route = builder.MapPost(UrlPath, CreateBooking);
        route.WithName(nameof(CreateBooking));
        route.Produces<BookingEntity>(StatusCodes.Status200OK);
        route.ProducesProblem(StatusCodes.Status404NotFound);
        route.ProducesProblem(StatusCodes.Status409Conflict);
        route.ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity);
    }
}