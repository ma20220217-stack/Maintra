using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class TechnicianService
    {
        public int Id { get; set; }

        [Required]
        public int TechnicianId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Technician Technician { get; set; } = null!;
        public Service Service { get; set; } = null!;
    }
}