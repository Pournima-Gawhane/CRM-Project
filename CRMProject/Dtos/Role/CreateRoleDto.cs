using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.Role
{
    public class CreateRoleDto
    {
        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100)]
        public string RoleName { get; set; } = string.Empty;
    }
}