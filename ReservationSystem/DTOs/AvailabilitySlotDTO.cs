using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.DTOs
{
    public class AvailabilitySlotDTO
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
    }
}
