using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int? IdPosition { get; set; }

    public string Email { get; set; } = null!;

    public string Pass { get; set; } = null!;

    public virtual Position? IdPositionNavigation { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<UserInProject> UserInProjects { get; set; } = new List<UserInProject>();
    public string Login { get; internal set; }
}
