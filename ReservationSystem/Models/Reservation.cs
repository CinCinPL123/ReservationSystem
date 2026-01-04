using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationSystem.Models
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Reservation
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }

        public int AvailabilitySlotId { get; set; }
        [ForeignKey("AvailabilitySlotId")]
        public virtual AvailabilitySlot AvailabilitySlot { get; set; }

        [Display(Name = "Data Rezerwacji")]
        public DateTime ReservationDate { get; set; } = DateTime.Now;

        [Display(Name = "Ilość")]
        public int Quantity { get; set; }

        [Display(Name = "Czas trwania (minuty)")]
        public int DurationMinutes { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    }
}
