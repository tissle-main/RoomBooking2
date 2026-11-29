using Facet;
using RoomBooking2.Domain.Entities.Rooms;

namespace RoomBooking2.WebAPI.Features.Rooms.Dtos;

[Facet(
    sourceType: typeof(RoomEntity),
    Include = [
        nameof(RoomEntity.Id),
        nameof(RoomEntity.Name)
    ]
)]
public sealed partial class RoomDto;