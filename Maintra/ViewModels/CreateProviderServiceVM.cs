
using System.ComponentModel.DataAnnotations;
using Maintra.Models;

namespace Maintra.ViewModels
{
    public class CreateProviderServiceVM
    {
        [Required]
        public int ServiceId { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Description { get; set; }
        public IEnumerable<Service>? Services { get; set; }
    }
}
