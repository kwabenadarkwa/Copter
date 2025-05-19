namespace Copter.Models;

using System.Collections.Generic;

public class TaskStatus
{
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}