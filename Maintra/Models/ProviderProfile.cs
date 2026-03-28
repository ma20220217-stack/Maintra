using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class ProviderProfile
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required(ErrorMessage = "About section is required")]
        [StringLength(1000, ErrorMessage = "About cannot exceed 1000 characters")]
        public string About { get; set; } = null!;

        [Required(ErrorMessage = "Working hours are required")]
        public string WorkingHours { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Provider Provider { get; set; } = null!;
    }

}
