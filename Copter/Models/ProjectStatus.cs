namespace Copter.Models;

using System.Collections.Generic;

public class ProjectStatus
{
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}