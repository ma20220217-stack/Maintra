using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class ProviderGallery
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required(ErrorMessage = "Image URL is required")]
        [Url(ErrorMessage = "Invalid image URL")]
        public string ImageUrl { get; set; } = null!;

        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters")]
        public string? Description { get; set; }

        public DateTime UploadedAt { get; set; }

        public Provider Provider { get; set; } = null!;
    }

}
