using System.ComponentModel.DataAnnotations;

namespace ST10448759PROG3AP2.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Client Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Region")]
        public string Region { get; set; } = string.Empty;

        [Display(Name = "Contact Number")]
        public string Contact { get; set; } = string.Empty;
    }
}
