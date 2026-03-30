using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class ProviderService
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Provider Provider { get; set; } = null!;

        public Service Service { get; set; } = null!;
    }

}
