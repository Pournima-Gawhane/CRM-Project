using System;
using System.Collections.Generic;

namespace CRMProject.Models;

public partial class TblUser
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string EmailAddress { get; set; } = null!;

    public string? MobileNumber { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? LocalAddress { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? Flag { get; set; }

    public int? RoleId { get; set; }

    public virtual TblRole? Role { get; set; }

    public virtual ICollection<TblUserLogin> TblUserLogins { get; set; } = new List<TblUserLogin>();
}
