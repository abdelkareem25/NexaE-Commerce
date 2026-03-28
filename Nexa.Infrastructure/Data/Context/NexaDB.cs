namespace Nexa.Infrastructure.Data.Context
{
    public class NexaDB : DbContext
    {
        public NexaDB(DbContextOptions<NexaDB> options) : base(options)
        {
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NexaDB).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        #region Tabels
        #region Identity
        public DbSet<User> Users { get; set; } 
        public DbSet<Role> Roles { get; set; } 
        public DbSet<Vendor> Vendors { get; set; } 
        public DbSet<UserRole> UserRoles { get; set; }
        #endregion
        #region E-Commerce
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Oreders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Product> Products { get; set; }
        #endregion
        #region Booking
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        #endregion
        #endregion
    }
}
