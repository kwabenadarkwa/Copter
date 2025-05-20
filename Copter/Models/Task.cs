using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("Task")]
public class Task : BaseModel
{
    [PrimaryKey("taskId")] public int TaskId { get; set; }

    [Column("title")] public string Title { get; set; } = string.Empty;

    [Column("statusId")] public int StatusId { get; set; }

    [Column("description")] public string? Description { get; set; }

    [Column("assignmentDate")] public DateTime? AssignmentDate { get; set; }

    [Column("completionDate")] public DateTime? CompletionDate { get; set; }

    [Column("projectId")] public int ProjectId { get; set; }

    [JsonIgnore] public TaskStatus? Status { get; set; }

    [JsonIgnore] public Project? Project { get; set; }

    [JsonIgnore] public ICollection<Message> Messages { get; set; } = new List<Message>();
}