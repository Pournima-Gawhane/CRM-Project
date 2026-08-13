using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.User
{
    public class DeactivateUserDto
    {
        [Required]
        public int UserId { get; set; }
    }
}