using RoomBooking2.WebAPI.Features.Bookings.CancelBooking;
using RoomBooking2.WebAPI.Features.Bookings.CreateBooking;
using RoomBooking2.WebAPI.Features.Bookings.GetActiveBookings;

namespace RoomBooking2.WebAPI.Features.Bookings;

public sealed class BookingFeatureProvider : FeatureProvider
{
    #region Base
    public override void MapEndpoints(WebApplication app)
    {
        app.MapGetActiveBookings();
        app.MapCreateBookingEndpoint();
        app.MapCancelBookingEndpoint();
    }
    #endregion
}