using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.DTOs
{
    public class ServiceObjectDTO
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa Obiektu")]
        public string Name { get; set; }

        [Display(Name = "Adres")]
        public string Address { get; set; }

        [Display(Name = "Opis")]
        public string Description { get; set; }
    }
}
