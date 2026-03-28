using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProviderId { get; set; }


        [Required]
        public int TechnicianId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Request Request { get; set; } = null!;

        public ApplicationUser applicationUser { get; set; } = null!;
        public Provider provider { get; set; } = null!;

        public Technician technician { get; set; } = null!;
        //public User User { get; set; } = null!;

    }
}

