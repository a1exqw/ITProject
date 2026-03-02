using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class RoleInProject
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<UserInProject> UserInProjects { get; set; } = new List<UserInProject>();
}
