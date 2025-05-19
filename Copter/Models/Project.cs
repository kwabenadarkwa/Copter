namespace Copter.Models;

using System;
using System.Collections.Generic;

public class Project
{
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public int PercentageComplete { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? CompletionDate { get; set; }

    public ProjectStatus? Status { get; set; }
    public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}