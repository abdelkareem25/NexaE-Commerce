namespace Nexa.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Email)
                   .IsRequired();

            builder.HasIndex(x => x.Email)
                   .IsUnique();

            // User -> Orders (1:N)
            builder.HasMany(x => x.Orders)
                   .WithOne(o => o.User)
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // User -> Vendor (1:1)
            builder.HasOne(x => x.Vendor)
                   .WithOne(v => v.User)
                   .HasForeignKey<Vendor>(v => v.UserId);

            // User -> Notifications
            builder.HasMany(x => x.Notifications)
                   .WithOne(n => n.User)
                   .HasForeignKey(n => n.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
