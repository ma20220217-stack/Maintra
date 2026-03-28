using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class CoverageArea
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Area name is required")]
        [StringLength(100, ErrorMessage = "Area name cannot exceed 100 characters")]
        public string Name { get; set; } = null!;

        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}

