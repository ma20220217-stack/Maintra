using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class UserFavoriteTechnician
    {
        public int Id { get; set; }

        [Required]
        public string ApplicationUserId { get; set; } = null!;

        [Required]
        public int TechnicianId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser ApplicationUser { get; set; } = null!;
        public Technician Technician { get; set; } = null!;
    }
}