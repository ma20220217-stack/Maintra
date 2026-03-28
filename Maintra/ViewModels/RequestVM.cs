using Maintra.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;

namespace Maintra.ViewModels
{
    public class RequestVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Service Type is required")]
        public string ServiceType { get; set; }
        public string Urgency { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public int locationId { get; internal set; }
        public string city { get; set; }
        public string? Photo { get; set; }

        [Required(ErrorMessage = "Desired Time is required")]
        public DateTime DesiredTime { get; set; }
        public string ApplicationUserId { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.New;
    }
}