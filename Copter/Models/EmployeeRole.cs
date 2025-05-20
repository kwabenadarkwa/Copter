using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

[Table("EmployeeRole")]
public class EmployeeRole : BaseModel
{
    [PrimaryKey("roleId")] public int RoleId { get; set; }

    [Column("roleName")] public string RoleName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}