namespace Nexa.Domain.Entites
{
    public class User : BaseEntity
    {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public string PhoneNumber { get; set; }
            public bool IsActive { get; set; } = true;

            public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
            public Vendor Vendor { get; set; }

            public ICollection<Order> Orders { get; set; } = new List<Order>();
            public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
            public ICollection<Review> Reviews { get; set; } = new List<Review>();
            public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        
    }
}
