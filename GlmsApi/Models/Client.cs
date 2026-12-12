using System.ComponentModel.DataAnnotations;

namespace GlmsApi.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public string Contact { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
