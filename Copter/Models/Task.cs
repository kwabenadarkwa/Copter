namespace Copter.Models;

using System;
using System.Collections.Generic;

public class Task
{
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public string? Description { get; set; }
    public DateTime? AssignmentDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public int ProjectId { get; set; }

    public TaskStatus? Status { get; set; }
    public Project? Project { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}