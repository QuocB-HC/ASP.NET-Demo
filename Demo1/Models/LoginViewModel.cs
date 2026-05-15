using System.ComponentModel.DataAnnotations;

namespace Demo1.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter user name or email")]
        [Display(Name = "User Name/Email")]
        public string? LoginInput { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }
    }
}
