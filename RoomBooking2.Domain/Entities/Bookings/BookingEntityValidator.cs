using RoomBooking2.Domain.Errors;

namespace RoomBooking2.Domain.Entities.Bookings;

public static class BookingEntityValidator
{
    public const int TitleMaxLength = 100;

    public static Error EmptyTitleError()
    {
        return new Error(
            "Booking.EmptyTitle",
            "Title of booking must not be empty.",
            ErrorType.Validation
        );
    }
    public static Error TooLargeTitleError()
    {
        return new Error(
            "Booking.TooLargeTitle",
            $"Title of booking must not exceed '{TitleMaxLength}' characters.",
            ErrorType.Validation
        );
    }
    public static Error InvalidBookingPeriodError()
    {
        return new Error(
            "Booking.InvalidBookingPeriod",
            $"Booking start time must be less then booking end time.",
            ErrorType.Validation
        );
    }
    public static IEnumerable<Error> Validate(this BookingEntity booking)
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
}