using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.User
{
    public class UpdateUserDto
    {
        [Required]
        public int UserID { get; set; }

        [Required(ErrorMessage = "User name is required")]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Birth date is required")]
        public DateOnly BirthDate { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required")]
        [Phone]
        public string MobileNumber { get; set; } = string.Empty;

        public string? LocalAddress { get; set; }
    }
}