using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class TechnicianProfile
    {
        public int Id { get; set; }

        [Required]
        public int TechnicianId { get; set; }

        [Required(ErrorMessage = "About section is required")]
        [StringLength(1000, ErrorMessage = "About cannot exceed 1000 characters")]
        public string? About { get; set; }

        [StringLength(200, ErrorMessage = "Working hours cannot exceed 200 characters")]
        public string? WorkingHours { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Technician Technician { get; set; } = null!;
    }
}