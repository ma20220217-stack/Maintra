using Maintra.Models;
using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class UserAddress
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [StringLength(100, ErrorMessage = "Label cannot exceed 100 characters")]
        public string? Label { get; set; }

        public DateTime CreatedAt { get; set; }

        //public User User { get; set; } = null!;

        public Location Location { get; set; } = null!;
    }

}