using RoomBooking2.Domain.Errors;

namespace RoomBooking2.WebAPI.Features.Rooms;

public static class RoomErrors
{
    public static Error NotFound(Guid roomId)
    {
        return new Error(
            "Room.NotFound",
            $"Room with id '{roomId}' not found.",
            ErrorType.NotFound
        );
    }
}