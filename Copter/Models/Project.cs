using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("Project")]
public class Project : BaseModel
{
    [PrimaryKey("projectId")] public int ProjectId { get; set; }

    [Column("title")] public string Title { get; set; } = string.Empty;

    [Column("statusId")] public int StatusId { get; set; }

    [Column("percentageComplete")]
    public int PercentageComplete { get; set; }

    [Column("description")] public string? Description { get; set; }

    [Column("startDate")] public DateTime? StartDate { get; set; }

    [Column("completionDate")] public DateTime? CompletionDate { get; set; }

    [JsonIgnore] public ProjectStatus? Status { get; set; }

    [JsonIgnore] public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();

    [JsonIgnore] public ICollection<Task> Tasks { get; set; } = new List<Task>();
}