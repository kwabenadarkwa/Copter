namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class Project : BaseModel
{
    [JsonPropertyName("projectId")] public int ProjectId { get; set; }

    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;

    [JsonPropertyName("statusId")] public int StatusId { get; set; }

    [JsonPropertyName("percentageComplete")]
    public int PercentageComplete { get; set; }

    [JsonPropertyName("description")] public string? Description { get; set; }

    [JsonPropertyName("startDate")] public DateTime? StartDate { get; set; }

    [JsonPropertyName("completionDate")] public DateTime? CompletionDate { get; set; }

    [JsonIgnore] public ProjectStatus? Status { get; set; }

    [JsonIgnore] public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();

    [JsonIgnore] public ICollection<Task> Tasks { get; set; } = new List<Task>();
}