using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Employee")]
public class Employee : BaseModel
{
    private const int MinimumNameCharacters = 2;
    private const int MaximumNameCharacters = 120;
    private const int TotalRoleNumber = 3;

    [PrimaryKey("employeeId")]
    [JsonProperty("employeeId")]
    [Key]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(MaximumNameCharacters, MinimumLength = MinimumNameCharacters,
        ErrorMessage = "First name must be between 2 and 120 characters")]
    [Column("firstName")]
    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;
    
    [Column("imageUrl")]
    [JsonProperty("imageUrl")]
    public string? ImageUrl { get; set; }

    [StringLength(MaximumNameCharacters, MinimumLength = MinimumNameCharacters,
        ErrorMessage = "Middle name must be between 2 and 120 characters")]
    [Column("middleName")]
    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(MaximumNameCharacters, MinimumLength = MinimumNameCharacters,
        ErrorMessage = "Last name must be between 2 and 120 characters")]
    [Column("lastName")]
    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(120, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 120 characters")]
    [Column("password")]
    [JsonProperty("password")]
    public string? Password { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number")]
    [Column("phoneNumber")]
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Role ID is required")]
    [Range(1, TotalRoleNumber, ErrorMessage = "Role ID must be greater than 0 and less than 3")]
    [Column("roleId")]
    [JsonProperty("roleId")]
    public int RoleId { get; set; }

    [JsonIgnore] public EmployeeRole? Role { get; set; }

    [JsonIgnore] public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
}