using System.Linq.Expressions;
using RoomBooking2.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using RoomBooking2.Domain.Entities.Bookings;

namespace RoomBooking2.Domain.Rules;

public static class BookingNotOverlapRule
{
    public static Error OverlapError()
    {
        return new Error(
            "Booking.Overlap",
            "Booking time period must not overlap with other ones.",
            ErrorType.Conflict
        );
    }
    public static Expression<Func<BookingEntity, bool>> Expression(BookingEntity booking)
    {
        return other => !other.Cancelled
                        && other.RoomId == booking.RoomId
                        && other.StartTime < booking.EndTime && other.EndTime > booking.StartTime; 
    }
    public static async ValueTask<Error?> CheckBookingNotOverlapAsync(
        this AppDbContext dbContext,
        BookingEntity booking,
        CancellationToken cancellationToken
    )
    {
        bool overlaps = await dbContext.Bookings.AsNoTracking().AnyAsync(Expression(booking), cancellationToken);
        return overlaps ? OverlapError() : null;
    }
}