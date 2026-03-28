using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [StringLength(500, ErrorMessage = "Preferences cannot exceed 500 characters")]
        public string? Preferences { get; set; }

        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ApplicationUser ApplicationUser { get; set; } = null!;
    }

}
