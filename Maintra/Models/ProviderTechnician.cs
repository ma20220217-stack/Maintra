using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class ProviderTechnician
    {
        public int Id { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required]
        public int ServicId { get; set; }

        [Required(ErrorMessage = "ProviderTechnician name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = null!;

        public Provider Provider { get; set; } = null!;

        public Service service { get; set; } = null!;
    }

}
