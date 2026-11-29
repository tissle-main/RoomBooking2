using RoomBooking2.Domain.Entities.Bookings;

namespace RoomBooking2.Domain.Entities.Rooms;

public sealed class RoomEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = "";
    public List<BookingEntity> Bookings { get; set; } = [];
}