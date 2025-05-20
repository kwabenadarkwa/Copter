using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Employee")]
public class Employee : BaseModel
{
    [PrimaryKey("employeeId")] public int EmployeeId { get; set; }

    [Column("firstName")] public string FirstName { get; set; } = string.Empty;

    [Column("middleName")] public string? MiddleName { get; set; }

    [Column("lastName")] public string LastName { get; set; } = string.Empty;

    [Column("email")] public string Email { get; set; } = string.Empty;

    [Column("password")] public string Password { get; set; } = string.Empty;

    [Column("phoneNumber")] public string? PhoneNumber { get; set; }

    [Column("roleId")] public int RoleId { get; set; }

    [JsonIgnore] public EmployeeRole? Role { get; set; }

    [JsonIgnore] public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
}