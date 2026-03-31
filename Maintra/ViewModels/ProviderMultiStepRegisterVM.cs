using System.ComponentModel.DataAnnotations;

namespace Maintra.ViewModels
{
    public class ProviderMultiStepRegisterVM
    {
        public int? ProviderId { get; set; }

        [Required(ErrorMessage = "Provider name is required")]
        [Display(Name = "Provider Name")]
        public string ProviderName { get; set; }

        [Required(ErrorMessage = "Registration number is required")]
        [Display(Name = "Registration Number")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Provider email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Provider Email")]
        public string ProviderEmail { get; set; }

        [Required(ErrorMessage = "Provider phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Provider Phone")]
        public string ProviderPhone { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string City { get; set; }

        [Required(ErrorMessage = "Office address is required")]
        [Display(Name = "Office Address")]
        public string OfficeAddress { get; set; }

        [Required(ErrorMessage = "Contact person is required")]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Contact phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Contact Phone")]
        public string ContactPhone { get; set; }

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

        [Display(Name = "Selected CoverageAreas")]
        public List<int> SelectedCoverageAreaIds { get; set; } = new List<int>();

        public string OtherServiceName { get; set; } 

        [Required(ErrorMessage = "Please select a subscription plan")]
        [Display(Name = "Subscription Plan")]
        public string SubscriptionPlan { get; set; }

        [Display(Name = "Business License")]
        public IFormFile? BusinessLicense { get; set; }

        [Display(Name = "Insurance Certificate")]
        public IFormFile? InsuranceCertificate { get; set; }

        [Display(Name = "Tax Registration")]
        public IFormFile? TaxRegistration { get; set; }

        [Display(Name = "Provider Profile")]
        public IFormFile? ProviderProfileDoc { get; set; }

        [Required(ErrorMessage = "You must agree to the terms and conditions")]
        [Display(Name = "Agree to Terms")]
        public bool AgreeToTerms { get; set; }

        public int CurrentStep { get; set; } = 1;
    }

    public class SubscriptionPlanVM
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "EGP";
        public string Features { get; set; }
    }
}
