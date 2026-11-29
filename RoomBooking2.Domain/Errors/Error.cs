namespace RoomBooking2.Domain.Errors;

public sealed record class Error(string ErrorCode, string ErrorDescription, ErrorType ErrorType);