
using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public class CreateQuoteVM
    {
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "ETA is required")]
        public DateTime Eta { get; set; }

        [Required]
        public QuoteStatuse QuoteStatuse { get; set; }

        [StringLength(300, ErrorMessage = "Details cannot exceed 300 characters")]
        public string? Details { get; set; }

        public string? ProviderName { get; set; }
        public string? ProviderLogo { get; set; }
    }
}
