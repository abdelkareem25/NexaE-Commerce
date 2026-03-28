namespace Nexa.Infrastructure.Data.Configurations
{
    public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StoreName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasMany(v => v.Products)
                   .WithOne(p => p.Vendor)
                   .HasForeignKey(p => p.VendorId);

            builder.HasMany(v => v.Services)
                   .WithOne(s => s.Vendor)
                   .HasForeignKey(s => s.VendorId);
        }
    }
}
