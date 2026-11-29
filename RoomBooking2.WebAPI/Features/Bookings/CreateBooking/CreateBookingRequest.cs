using Facet;
using RoomBooking2.Domain.Entities.Bookings;

namespace RoomBooking2.WebAPI.Features.Bookings.CreateBooking;

[Facet(
    sourceType: typeof(BookingEntity),
    Include = [
        nameof(BookingEntity.RoomId),
        nameof(BookingEntity.StartTime),
        nameof(BookingEntity.EndTime)
    ],
    GenerateToSource = true
)]
public sealed partial record class CreateBookingRequest;