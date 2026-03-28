using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Maintra.ViewModels
{
    public class TechnicianEditVM
    {
        internal object TechnicianProfile;

        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;


        public string? Docs { get; set; }


        public IFormFile? DocsFile { get; set; }

        public string? Logo { get; set; }
        public IFormFile? LogoFile { get; set; }

        public double Rating { get; set; }
        public string? Description { get; set; }

        public string? Website { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; } = null!;

        [Required]
        public string ContactPhone { get; set; } = null!;

        public bool Status { get; set; }
    }
}