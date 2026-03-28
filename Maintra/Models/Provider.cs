using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    
        public class Provider
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Provider name is required")]
            [StringLength(100, ErrorMessage = "Provider name cannot exceed 100 characters")]
            public string Name { get; set; } = null!;

            [Url(ErrorMessage = "Docs must be a valid URL")]
            public string? Docs { get; set; }

            [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
            public double Rating { get; set; }

            [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string? Description { get; set; }

            [Url(ErrorMessage = "Logo must be a valid URL")]
            public string? Logo { get; set; }

            [Url(ErrorMessage = "Website must be a valid URL")]
            public string? Website { get; set; }

            [Required(ErrorMessage = "Contact email is required")]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            public string ContactEmail { get; set; } = null!;

            [Required(ErrorMessage = "Contact phone is required")]
            [Phone(ErrorMessage = "Invalid phone number")]
            public string ContactPhone { get; set; } = null!;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public ProviderProfile ProviderProfile { get; set; } = null!;
            public List<Review> Reviews { get; set; }
            public bool Status { get; internal set; }
            public string ApplicationUserId { get; set; }
    }



    
    
}
