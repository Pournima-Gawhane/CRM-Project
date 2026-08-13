using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.User
{
    public class ForgotPasswordDto
    {
    
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;
    }
}