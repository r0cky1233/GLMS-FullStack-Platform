using System.ComponentModel.DataAnnotations;

namespace ST10448759PROG3AP2.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required(ErrorMessage = "Please select a contract")]
        [Display(Name = "Contract")]
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Cost (ZAR)")]
        public decimal Cost { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "In Progress";

        public DateTime CreatedAt { get; set; }

        public Contract? Contract { get; set; }
    }
}
