namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class Task : BaseModel
{
    [JsonPropertyName("taskId")] public int TaskId { get; set; }

    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;

    [JsonPropertyName("statusId")] public int StatusId { get; set; }

    [JsonPropertyName("description")] public string? Description { get; set; }

    [JsonPropertyName("assignmentDate")] public DateTime? AssignmentDate { get; set; }

    [JsonPropertyName("completionDate")] public DateTime? CompletionDate { get; set; }

    [JsonPropertyName("projectId")] public int ProjectId { get; set; }

    [JsonIgnore] public TaskStatus? Status { get; set; }

    [JsonIgnore] public Project? Project { get; set; }

    [JsonIgnore] public ICollection<Message> Messages { get; set; } = new List<Message>();
}