namespace RoomBooking2.Domain.Errors;

public enum ErrorType
{
    Failure,
    Unauthorized,
    Forbidden,
    Validation,
    NotFound,
    Conflict
}