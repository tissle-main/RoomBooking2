using RoomBooking2.WebAPI.Features.Bookings.CancelBooking;

namespace RoomBooking2.WebAPI.Features.Bookings;

public sealed class BookingFeatureProvider : FeatureProvider
{
    #region Base
    public override void MapEndpoints(WebApplication app)
    {
        app.MapCancelBookingEndpoint();
    }
    #endregion
}