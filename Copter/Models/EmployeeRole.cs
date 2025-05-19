namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class EmployeeRole : BaseModel
{
    [JsonPropertyName("roleId")] public int RoleId { get; set; }

    [JsonPropertyName("roleName")] public string RoleName { get; set; } = string.Empty;

    [JsonIgnore] public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}