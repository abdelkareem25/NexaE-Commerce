namespace Nexa.Infrastructure.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasMany(s => s.TimeSlots)
                   .WithOne(ts => ts.Service)
                   .HasForeignKey(ts => ts.ServiceId);
        }
    }
}
