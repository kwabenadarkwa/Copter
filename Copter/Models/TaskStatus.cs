namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class TaskStatus : BaseModel
{
    [JsonPropertyName("statusId")] public int StatusId { get; set; }

    [JsonPropertyName("statusName")] public string StatusName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Task> Tasks { get; set; } = new List<Task>();
}