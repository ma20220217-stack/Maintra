
using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class ProviderSocialLink
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required(ErrorMessage = "Platform name is required")]
        public string PlatformName { get; set; } = null!;

        [Required(ErrorMessage = "Profile URL is required")]
        [Url(ErrorMessage = "Invalid profile URL")]
        public string ProfileUrl { get; set; } = null!;

        [Url(ErrorMessage = "Invalid icon URL")]
        public string? IconUrl { get; set; }

        public bool IsActive { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        public Provider Provider { get; set; } = null!;
    }

}
