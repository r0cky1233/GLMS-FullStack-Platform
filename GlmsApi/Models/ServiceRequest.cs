using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlmsApi.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        public string Status { get; set; } = "In Progress";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("ContractId")]
        public Contract? Contract { get; set; }
    }
}
