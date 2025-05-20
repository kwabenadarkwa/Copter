using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Employee")]
public class Employee : BaseModel
{
    [PrimaryKey("employeeId")]
    [JsonProperty("employeeId")]
    public int EmployeeId { get; set; }

    [Column("firstName")]
    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [Column("middleName")]
    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [Column("lastName")]
    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonProperty("email")] public string Email { get; set; } = string.Empty;

    [Column("password")]
    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;

    [Column("phoneNumber")]
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [Column("roleId")]
    [JsonProperty("roleId")]
    public int RoleId { get; set; }

    [JsonIgnore] public EmployeeRole? Role { get; set; }

    [JsonIgnore] public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
}