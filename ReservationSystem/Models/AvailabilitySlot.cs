using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationSystem.Models
{
    public class AvailabilitySlot
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Termin")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "Dostępna Ilość")]
        public int Capacity { get; set; }

        [Display(Name = "Minimalny Czas (minuty)")]
        public int? MinDurationMinutes { get; set; }

        public int ReservationItemId { get; set; }
        [ForeignKey("ReservationItemId")]
        public virtual ReservationItem ReservationItem { get; set; }
    }
}
