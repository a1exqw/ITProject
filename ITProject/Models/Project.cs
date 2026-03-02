using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class Project
{
    public int Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? DateOfStart { get; set; }

    public int? IdUser { get; set; }

    public virtual User? IdUserNavigation { get; set; }

    public virtual ICollection<UserInProject> UserInProjects { get; set; } = new List<UserInProject>();
}
