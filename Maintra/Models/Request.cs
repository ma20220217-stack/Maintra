using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public enum RequestStatus
    {
        New,
        Pending,
        Accepted,
        completed,
        cancelled,
        PendingExecution

    }

    public class Request
    {
        public int Id { get; set; }




        public int ServiceId { get; set; }


        public int LocationId { get; set; }

        [Required]
        public string? Description { get; set; }
        //public string ServiceType { get; set; }

        //public string Urgency { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }

        [Required]
        public RequestStatus Status { get; set; }

        public int? AssignedProviderId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Photo { get; set; }
        public string ApplicationUserId { get; set; } = string.Empty;

        //[ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; } = null!;



        public Location Location { get; set; } = null!;
        //[ForeignKey(nameof(AssignedproviderId))]
        public Provider? AssignedproviderId { get; set; }
        public Transaction? Transaction { get; set; }
        public Review? Review { get; set; }
        public Service Service { get; set; }
    }

}
