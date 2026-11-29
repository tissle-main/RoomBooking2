using RoomBooking2.Domain.Entities.Rooms;

namespace RoomBooking2.Domain.Entities.Bookings;

public sealed class BookingEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Title { get; set; } = "";
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public bool Cancelled { get; set; }
    public Guid RoomId { get; set; }
    public RoomEntity? Room { get; set; }

    public BookingEntity Normalize()
    {
        Title = Title.Trim();
        StartTime = StartTime.ToUniversalTime();
        EndTime = EndTime.ToUniversalTime();
        return this;
    }
}