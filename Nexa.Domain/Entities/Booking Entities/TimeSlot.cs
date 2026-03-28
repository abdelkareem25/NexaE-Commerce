
namespace Nexa.Domain.Entites.Booking_Entities
{
    public class TimeSlot : BaseEntity
    {
        public int ServiceId { get; set; }
        public Service Service { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public bool IsAvailable { get; set; } = true;

        public Booking Booking { get; set; }
    }
}
