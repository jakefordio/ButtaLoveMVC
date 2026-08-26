using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.ViewModels
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [DisplayName("First Name")]
        [StringLength(100)]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [DisplayName("Last Name")]
        [StringLength(100)]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [DisplayName("Email Address")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Birth month is required")]
        [DisplayName("Month of Birth")]
        [Range(1, 12, ErrorMessage = "Birth month must be between 1 and 12")]
        public required int BirthMonth { get; set; }

        [Required(ErrorMessage = "Birth day is required")]
        [DisplayName("Day of Birth")]
        [Range(1, 31, ErrorMessage = "Birth day must be between 1 and 31")]
        public required int BirthDay { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [DisplayName("Street Address")]
        public required string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        public required string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        public required string State { get; set; }

        [Required(ErrorMessage = "Zip code is required")]
        [DisplayName("Zip Code")]
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip Code")]
        public required string Zip { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [DisplayName("Phone Number")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public required string Phone { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
    }
}
