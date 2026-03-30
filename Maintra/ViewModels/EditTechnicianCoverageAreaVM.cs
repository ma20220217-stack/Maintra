
using System.ComponentModel.DataAnnotations;
using Maintra.Models;

namespace Maintra.ViewModels
{
    public class EditTechnicianCoverageAreaVM
    {
        public int Id { get; set; }


        [Required]
        public int AreaId { get; set; }

        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters")]
        public string? Description { get; set; }
        public IEnumerable<CoverageArea>? CoverageAreas { get; set; }
    }
}
