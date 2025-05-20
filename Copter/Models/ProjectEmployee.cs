using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("ProjectEmployee")]
public class ProjectEmployee : BaseModel
{
    [PrimaryKey("projectEmployeeId")]
    public int ProjectEmployeeId { get; set; }

    [Column("employeeId")] public int EmployeeId { get; set; }

    [Column("projectId")] public int ProjectId { get; set; }

    [JsonIgnore] public Employee? Employee { get; set; }

    [JsonIgnore] public Project? Project { get; set; }
}