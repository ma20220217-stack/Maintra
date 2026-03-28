using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    public enum QuoteStatuse
    {
        pending,
        accepted,
        rejected
    }
    public class Quote
    {
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public QuoteStatuse quoteStatuse { get; set; }

        [Required]
        public int ProviderId { get; set; }

        [Required]
        public int? TechnicianId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public DateTime Eta { get; set; } = DateTime.UtcNow;

        public Request Request { get; set; } = null!;

        public Provider Provider { get; set; } = null!;

        public Technician? Technician { get; set; }
    }

}
