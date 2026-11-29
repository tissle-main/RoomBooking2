using Bogus;

namespace RoomBooking2.Domain.Entities.Bookings;

public static class BookingEntityFaker
{
    extension(Faker<BookingEntity> thisFaker)
    {
        public Faker<BookingEntity> Valid(TimeSpan periodOffset = default)
        {
            return thisFaker.CustomInstantiator(gen =>
            {
                DateTimeOffset startTime = gen.Date.SoonOffset().Add(periodOffset);
                DateTimeOffset endTime = gen.Date.SoonOffset().AddDays(1).Add(periodOffset);
                return new BookingEntity()
                {
                    Title = gen.Random.String2(BookingEntityValidator.TitleMaxLength),
                    StartTime = startTime,
                    EndTime = endTime
                };
            });
        }
        public Faker<BookingEntity> WithEmptyTitle()
        {
            return thisFaker.RuleFor(b => b.Title, string.Empty);
        }
        public Faker<BookingEntity> WithTooLargeTitle()
        {
            return thisFaker.RuleFor(b => b.Title, gen =>
            {
                return gen.Random.String2(BookingEntityValidator.TitleMaxLength + 1);
            });
        }
        public Faker<BookingEntity> WithInvalidPeriod(TimeSpan periodOffset = default)
        {
            thisFaker.RuleFor(b => b.StartTime, gen => gen.Date.SoonOffset().Add(periodOffset));
            return thisFaker.RuleFor(b => b.EndTime, gen => gen.Date.SoonOffset().AddDays(-1).Add(periodOffset));
        }
        public Faker<BookingEntity> WithRoomId(Guid roomId)
        {
            return thisFaker.RuleFor(b => b.RoomId, roomId);
        }
    }
}