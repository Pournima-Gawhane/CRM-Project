namespace CRMProject.Dtos.User
{
    public class UserResponseDto
    {

        public int UserID { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string? Gender { get; set; }

        public DateOnly? BirthDate { get; set; }

        public string EmailAddress { get; set; } = string.Empty;

        public string? MobileNumber { get; set; }

        public string? ProfilePhoto { get; set; }

        public string? LocalAddress { get; set; }

        public DateTime RegistrationDate { get; set; }

        public bool IsActive { get; set; }

        public string? RoleName { get; set; }
    }
}