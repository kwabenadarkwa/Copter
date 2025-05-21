using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ProjectEmployee")]
public class ProjectEmployee : BaseModel
{
    [PrimaryKey("projectEmployeeId")]
    [JsonProperty("projectEmployeeId")]
    [Key]
    public int ProjectEmployeeId { get; set; }

    [Required(ErrorMessage = "Employee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID is required")]
    [Column("employeeId")]
    [JsonProperty("employeeId")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Project ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Project ID is required")]
    [Column("projectId")]
    [JsonProperty("projectId")]
    public int ProjectId { get; set; }

    [JsonIgnore]
    public Employee? Employee { get; set; }

    [JsonIgnore]
    public Project? Project { get; set; }
}