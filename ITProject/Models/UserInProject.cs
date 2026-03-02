using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class UserInProject
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public int IdProject { get; set; }

    public int IdRoleInProject { get; set; }

    public virtual Project IdProjectNavigation { get; set; } = null!;

    public virtual RoleInProject IdRoleInProjectNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;
}
