using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class Task
{
    public int Id { get; set; }

    public string NameTask { get; set; } = null!;

    public string? Description { get; set; }

    public int IdStatus { get; set; }

    public int? IdPrioritet { get; set; }

    public int? IdUserInProject { get; set; }

    public DateOnly DateOfCreate { get; set; }

    public DateOnly? DateOfEnd { get; set; }

    public virtual Priority? IdPrioritetNavigation { get; set; }

    public virtual Status IdStatusNavigation { get; set; } = null!;

    public virtual User? IdUserInProjectNavigation { get; set; }
}
