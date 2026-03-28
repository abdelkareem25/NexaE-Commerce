namespace Nexa.Domain.Entites.E_Commerce_Entities
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Payment Payment { get; set; }
    }
}
