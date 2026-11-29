using RoomBooking2.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace RoomBooking2.Domain.Entities.Bookings;

public static class BookingEntityValidator
{
    public const int TitleMaxLength = 100;

    public static Error EmptyTitleError()
    {
        return new Error("Booking.EmptyTitle", "Title of booking must not be empty.");
    }
    public static Error TooLargeTitleError()
    {
        return new Error("Booking.TooLargeTitle", $"Title of booking must not exceed '{TitleMaxLength}' characters.");
    }
    public static Error InvalidBookingPeriodError()
    {
        return new Error("Booking.InvalidBookingPeriod", $"Booking start time must be less then booking end time.");
    }
    public static Error OverlapError()
    {
        return new Error("Booking.Overlap", "Booking reservation period must not overlap with other ones.");
    }
    public static IEnumerable<Error> CheckValid(this BookingEntity booking)
    {
        if(string.IsNullOrWhiteSpace(booking.Title))
        {
            yield return EmptyTitleError();
        }
        if(booking.Title.Length > TitleMaxLength)
        {
            yield return TooLargeTitleError();
        }
        if(booking.StartTime >= booking.EndTime)
        {
            yield return InvalidBookingPeriodError();
        }
    }
    public static async ValueTask<Error?> CheckOverlapAsync(
        this BookingEntity booking,
        AppDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        bool overlaps = await dbContext.Bookings.AnyAsync(
            b => !b.Cancelled && b.StartTime < booking.EndTime && b.EndTime > booking.StartTime,
            cancellationToken
        );
        return overlaps ? OverlapError() : null;
    }
}