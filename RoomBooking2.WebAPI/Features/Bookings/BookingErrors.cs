using RoomBooking2.Domain.Errors;

namespace RoomBooking2.WebAPI.Features.Bookings;

public static class BookingErrors
{
    public static Error NotFound(Guid bookingId)
    {
        return new Error(
            "Booking.NotFound",
            $"Booking with id '{bookingId}' not found.",
            ErrorType.NotFound
        );
    }
}