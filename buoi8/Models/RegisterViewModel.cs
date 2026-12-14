using System.ComponentModel.DataAnnotations;

namespace buoi8.Models
{
    public class RegisterViewModel
    {
        [EmailAddress]
        [Display(Name = "Email")]
   
        public string Email { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
