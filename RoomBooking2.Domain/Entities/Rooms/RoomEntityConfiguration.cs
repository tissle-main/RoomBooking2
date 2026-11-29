using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RoomBooking2.Domain.Entities.Rooms;

public sealed class RoomEntityConfiguration : IEntityTypeConfiguration<RoomEntity>
{
    #region IEntityTypeConfiguration<RoomEntity>
    public void Configure(EntityTypeBuilder<RoomEntity> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(RoomEntityValidator.NameMaxLength);
    }
    #endregion
}