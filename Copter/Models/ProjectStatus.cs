namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class ProjectStatus : BaseModel
{
    [JsonPropertyName("statusId")] public int StatusId { get; set; }

    [JsonPropertyName("statusName")] public string StatusName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Project> Projects { get; set; } = new List<Project>();
}