using System.ComponentModel.DataAnnotations;

namespace Maintra.Models
{

    public class Location
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Address Line 1 is required")]
        [StringLength(200, ErrorMessage = "Address Line 1 cannot exceed 200 characters")]
        public string AddressLine1 { get; set; } = null!;

        [StringLength(200, ErrorMessage = "Address Line 2 cannot exceed 200 characters")]
        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Region is required")]
        [StringLength(100, ErrorMessage = "Region cannot exceed 100 characters")]
        public string Region { get; set; } = null!;

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        public string Country { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public double Longitude { get; set; }
    }

}
