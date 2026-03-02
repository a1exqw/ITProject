using System;
using System.Collections.Generic;

namespace ITProject.Models;

public partial class Priority
{
    public int Id { get; set; }

    public string PrioritetName { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
