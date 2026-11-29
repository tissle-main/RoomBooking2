using System.Collections.Frozen;
using RoomBooking2.WebAPI.Features;
using RoomBooking2.WebAPI.Features.Rooms;
using RoomBooking2.WebAPI.Features.Bookings;

namespace RoomBooking2.WebAPI;

public static class DIContainer
{
    public static FrozenSet<FeatureProvider> Features { get; } = [
        new RoomFeatureProvider(),
        new BookingFeatureProvider()
    ];

    public static void AddFeatureServices(this WebApplicationBuilder builder)
    {
        foreach(FeatureProvider feature in Features)
        {
            feature.AddServices(builder);
        }
    }
    public static void UseFeatureMiddlewares(this WebApplication app)
    {
        foreach(FeatureProvider feature in Features)
        {
            feature.UseMiddleware(app);
        }
    }
    public static void MapFeatureEndpoints(this WebApplication app)
    {
        foreach(FeatureProvider feature in Features)
        {
            feature.MapEndpoints(app);
        }
    }
}