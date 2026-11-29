using RoomBooking2.Domain.Errors;

namespace RoomBooking2.Domain.Entities.Rooms;

public static class RoomEntityValidator
{
    public const int NameMaxLength = 100;

    public static Error EmptyNameError()
    {
        return new Error(
            "Room.EmptyName",
            "Name of room must not be empty.",
            ErrorType.Validation
        );
    }
    public static Error TooLargeNameError()
    {
        return new Error(
            "Room.TooLargeName",
            $"Name of room must not exceed '{NameMaxLength}' characters.",
            ErrorType.Validation
        );
    }
    public static IEnumerable<Error> Validate(this RoomEntity room)
    {
        if(string.IsNullOrWhiteSpace(room.Name))
        {
            yield return EmptyNameError();
        }
        if(room.Name.Length > NameMaxLength)
        {
            yield return TooLargeNameError();
        }
    }
}