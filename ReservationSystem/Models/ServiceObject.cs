using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservationSystem.Models
{
    public class ServiceObject
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa Obiektu")]
        public string Name { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [ForeignKey("Provider")]
        public string ProviderId { get; set; }
        public virtual AppUser Provider { get; set; }

        public virtual ICollection<ReservationItem> ReservationItems { get; set; }

        [Display(Name = "Kategoria")]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [Display(Name = "Termin Anulowania (godziny)")]
        [Range(0, 720)]
        public int CancellationDeadlineHours { get; set; } = 24;
    }
}
