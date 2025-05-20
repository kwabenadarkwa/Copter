using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("TaskStatus")]
public class TaskStatus : BaseModel
{
    [PrimaryKey("statusId")] public int StatusId { get; set; }

    [Column("statusName")] public string StatusName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Task> Tasks { get; set; } = new List<Task>();
}