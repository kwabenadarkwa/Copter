using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("ProjectStatus")]
public class ProjectStatus : BaseModel
{
    [PrimaryKey("statusId")] public int StatusId { get; set; }

    [Column("statusName")] public string StatusName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Project> Projects { get; set; } = new List<Project>();
}