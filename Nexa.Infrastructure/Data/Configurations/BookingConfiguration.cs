namespace Nexa.Infrastructure.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(b => b.User)
                   .WithMany(u => u.Bookings)
                   .HasForeignKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Service)
                   .WithMany(s => s.Bookings)
                   .HasForeignKey(b => b.ServiceId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
