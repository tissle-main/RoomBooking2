namespace RoomBooking2.Domain.Errors;

public readonly union ErrorOr<T>(Error, T);