
namespace Nexa.Infrastructure.Data.Configurations
{
    public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
    {
        public void Configure(EntityTypeBuilder<TimeSlot> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(ts => ts.Booking)
                   .WithOne(b => b.TimeSlot)
                   .HasForeignKey<Booking>(b => b.TimeSlotId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
