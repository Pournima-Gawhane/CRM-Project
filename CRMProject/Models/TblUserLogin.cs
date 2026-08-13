using System;
using System.Collections.Generic;

namespace CRMProject.Models;

public partial class TblUserLogin
{
    public int LoginId { get; set; }

    public string Password { get; set; } = null!;

    public DateTime? PasswordChangeDate { get; set; }

    public int? UserId { get; set; }

    public virtual TblUser? User { get; set; }
}
