//using Maintra.Models;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace Maintra.Models
//{
//    public class Technician
//    {
//        public int Id { get; set; }

//        [Required]
//        public int? ServiceId { get; set; }  

//        [Required(ErrorMessage = "Technician Name Required")]
//        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
//        public string Name { get; set; } = null!;

//        [Required(ErrorMessage = "National ID Required")]
//        [StringLength(14, MinimumLength = 14, ErrorMessage = "National ID Must Be 14 Number")]
//        public string NationalId { get; set; } = null!;

//        public string? NationalIdCardPath { get; set; }

//        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
//        public double Rating { get; set; }

//        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
//        public string? Description { get; set; }

//        [Url(ErrorMessage = "Profile picture must be a valid URL")]
//        public string? ProfilePicture { get; set; }

//        [Phone(ErrorMessage = "Invalid phone number")]
//        public string? Phone { get; set; }

//        public string? City { get; set; }

//        public List<Review> Reviews { get; set; }

//        public bool IsVerified { get; set; } = false;
//        public bool IsActive { get; set; } = true;
//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
//        public DateTime UpdatedAt { get; set; }
//        public Service? Service { get; set; } = null!;

//        [ForeignKey(nameof(ApplicationUser))]
//        public string ApplicationUserId { get; set; } = null!;
//        public ApplicationUser ApplicationUser { get; set; } = null!;
//        public TechnicianProfile? TechnicianProfile { get; set; }
//        public List<TechnicianService> TechnicianServices { get; set; } = new();
//        public List<TechnicianCoverageArea> TechnicianCoverageAreas { get; set; } = new();
//        public List<TechnicianGallery> TechnicianGalleries { get; set; } = new();
//        public List<TechnicianSocialLink> TechnicianSocialLinks { get; set; } = new();
//        public List<UserFavoriteTechnician> UserFavoriteTechnician { get; set; } = new();
//    }
//}


using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{

    public class Technician
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Technician name is required")]
        [StringLength(100, ErrorMessage = "Technician name cannot exceed 100 characters")]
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

        public TechnicianProfile TechnicianProfile { get; set; } = null!;
        public List<Review> Reviews { get; set; }
        public bool Status { get; internal set; }
        public string ApplicationUserId { get; set; }
    }





}
