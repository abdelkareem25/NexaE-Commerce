namespace Nexa.Domain.Entites
{
    public class Vendor : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public string StoreName { get; set; }
        public string Description { get; set; }
        public bool IsApproved { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
