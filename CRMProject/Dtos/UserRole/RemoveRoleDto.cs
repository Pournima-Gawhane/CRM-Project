using System.ComponentModel.DataAnnotations;

namespace CRMProject.Dtos.UserRole
{
    public class RemoveRoleDto
    {
            [Required]
            public int UserId { get; set; }

            [Required]
            public List<int> RoleIds { get; set; } = new();
        }
    }
