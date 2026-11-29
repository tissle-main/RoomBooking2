using RoomBooking2.WebAPI.Features.Rooms.GetRooms;

namespace RoomBooking2.WebAPI.Features.Rooms;

public sealed class RoomFeatureProvider : FeatureProvider
{
    #region Base
    public override void MapEndpoints(WebApplication app)
    {
        app.MapGetRoomsEndpoint();
    }
    #endregion
}