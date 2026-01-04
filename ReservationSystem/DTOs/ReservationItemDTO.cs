using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.DTOs
{
    public class ReservationItemDTO
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa Elementu")]
        public string Name { get; set; }

        [Display(Name = "Opis/Parametry")]
        public string Description { get; set; }

        public int ServiceObjectId { get; set; }
    }
}
