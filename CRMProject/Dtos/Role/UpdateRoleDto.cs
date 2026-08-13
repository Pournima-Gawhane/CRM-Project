using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.Role
{
    public class UpdateRoleDto
    {
        [Required]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100)]
        public string RoleName { get; set; } = string.Empty;
    }
}