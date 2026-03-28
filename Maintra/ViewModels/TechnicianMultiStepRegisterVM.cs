using System.ComponentModel.DataAnnotations;

namespace Maintra.ViewModels
{
    public class TechnicianMultiStepRegisterVM
    {
        public int? TechnicianId { get; set; }

        [Required(ErrorMessage = "Technician name is required")]
        [Display(Name = "Technician Name")]
        public string TechnicianName { get; set; }

        [Required(ErrorMessage = "NationalID is required")]
        [Display(Name = " NationalID")]
        public string NationalID { get; set; }

        [Required(ErrorMessage = "Technician email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Technician Email")]
        public string TechnicianEmail { get; set; }

        [Required(ErrorMessage = "Technician phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Technician Phone")]
        public string TechnicianPhone { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string City { get; set; }

        [Required(ErrorMessage = "Office address is required")]
        [Display(Name = "Office Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Selected Services")]
        public List<int> SelectedServiceIds { get; set; } = new();

        [Required(ErrorMessage = "Please select a subscription plan")]
        [Display(Name = "Subscription Plan")]
        public string SubscriptionPlan { get; set; } = "Bronze";

        [Display(Name = "NationalIDFront")]
        public IFormFile? NationalIDFront { get; set; }

        [Display(Name = "NationalIDBack")]
        public IFormFile? NationalIDBack { get; set; }

        [Display(Name = "CV")]
        public IFormFile? CV { get; set; }

        [Required(ErrorMessage = "You must agree to the terms and conditions")]
        [Display(Name = "Agree to Terms")]
        public bool AgreeToTerms { get; set; }

        public int CurrentStep { get; set; } = 1;
    }

    public class SubscriptionPlantVM
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "EGP";
        public string Features { get; set; }
    }
}
