namespace Copter.Models;

using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class ProjectEmployee : BaseModel
{
    [JsonPropertyName("projectEmployeeId")]
    public int ProjectEmployeeId { get; set; }

    [JsonPropertyName("employeeId")] public int EmployeeId { get; set; }

    [JsonPropertyName("projectId")] public int ProjectId { get; set; }

    [JsonIgnore] public Employee? Employee { get; set; }

    [JsonIgnore] public Project? Project { get; set; }
}