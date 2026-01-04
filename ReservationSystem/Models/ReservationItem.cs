using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationSystem.Models
{
    public class ReservationItem
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa Elementu")]
        public string Name { get; set; }

        [Display(Name = "Opis/Parametry")]
        public string? Description { get; set; }

        public int ServiceObjectId { get; set; }
        [ForeignKey("ServiceObjectId")]
        public virtual ServiceObject ServiceObject { get; set; }

        public virtual ICollection<AvailabilitySlot> AvailabilitySlots { get; set; }
    }
}
