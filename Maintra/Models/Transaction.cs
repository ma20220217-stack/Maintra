using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{
    
        public class Transaction
        {
            public int Id { get; set; }

            [Required]
            public int RequestId { get; set; }

            [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
            public decimal Amount { get; set; }

            [Required(ErrorMessage = "Gateway is required")]
            [StringLength(50, ErrorMessage = "Gateway cannot exceed 50 characters")]
            public string Gateway { get; set; } = null!;

            [Required(ErrorMessage = "Status is required")]
            [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
            public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Request Request { get; set; } = null!;
        }

    }

