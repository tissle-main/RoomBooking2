using Bogus;

namespace RoomBooking2.Domain.Entities.Rooms;

public static class RoomEntityFaker
{
    extension(Faker<RoomEntity> thisFaker)
    {
        public Faker<RoomEntity> Valid()
        {
            return thisFaker.CustomInstantiator(gen =>
            {
                return new RoomEntity()
                {
                    Name = gen.Random.String2(RoomEntityValidator.NameMaxLength)
                };
            });
        }
        public Faker<RoomEntity> WithEmptyName()
        {
            return thisFaker.RuleFor(r => r.Name, string.Empty);
        }
        public Faker<RoomEntity> WithTooLargeName()
        {
            return thisFaker.RuleFor(r => r.Name, gen =>
            {
                return gen.Random.String2(RoomEntityValidator.NameMaxLength + 1);
            });
        }
    }
}