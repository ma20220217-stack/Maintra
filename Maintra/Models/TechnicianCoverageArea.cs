using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public class TechnicianCoverageArea
    {
        public int Id { get; set; }

        [Required]
        public int TechnicianId { get; set; }

        [Required]
        public int AreaId { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Technician Technician { get; set; } = null!;

        [ForeignKey("AreaId")]
        public CoverageArea CoverageArea { get; set; } = null!;
    }
}