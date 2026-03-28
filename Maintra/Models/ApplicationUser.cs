using Maintra.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maintra.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? UserRole { get; set; }

        public string City { get; set; } = string.Empty;
        public int? ProviderId { get; set; }

        public Provider? Provider { get; set; }

        public int? TechnicianId { get; set; }

        [ForeignKey(nameof(TechnicianId))]
        public Technician? Technician { get; set; }
    }
}