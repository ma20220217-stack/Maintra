using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public class ProviderCoverageArea
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required]
        public int AreaId { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Provider Provider { get; set; } = null!;

        [ForeignKey("AreaId")]
        public CoverageArea CoverageArea { get; set; } = null!;
    }

}
