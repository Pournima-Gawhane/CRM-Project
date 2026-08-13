using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.User
{
    public class ActivateUserDto
    {
        [Required]
        public int UserId { get; set; }
    }
}