using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Nazwa Kategorii")]
        public string Name { get; set; }
    }
}
