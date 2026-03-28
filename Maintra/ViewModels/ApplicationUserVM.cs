namespace Maintra.ViewModels
{
    public class ApplicationUserVM
    {
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string? CurrentPassword { get; set; }

        public string? NewPassword { get; set; }

        public string City { get; set; } = string.Empty;
        public int? ProviderId { get; set; }

        internal T Adapt<T>()
        {
            throw new NotImplementedException();
        }
    }
}