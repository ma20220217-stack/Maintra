using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public class UserFavoriteProvider
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProviderId { get; set; }

        public DateTime CreatedAt { get; set; }

        public ApplicationUser  ApplicationUser  { get; set; } = null!;

        public Provider Provider { get; set; } = null!;
    }

}
