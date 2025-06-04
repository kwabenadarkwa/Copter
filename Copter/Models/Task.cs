using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Task")]
public class Task : BaseModel
{
    private static readonly int? UnassignedEmployeeId = 0;

    [PrimaryKey("taskId")]
    [JsonProperty("taskId")]
    [Key]
    public int TaskId { get; set; }

    [Required(ErrorMessage = "Task title is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters")]
    [Column("title")]
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Status ID is required")]
    [Column("statusId")]
    [JsonProperty("statusId")]
    public int StatusId { get; set; }

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    [Column("description")]
    [JsonProperty("description")]
    public string? Description { get; set; }

    [Column("assignmentDate")]
    [JsonProperty("assignmentDate")]
    public DateTime? AssignmentDate { get; set; }

    [Column("completionDate")]
    [JsonProperty("completionDate")]
    public DateTime? CompletionDate { get; set; }

    [Required(ErrorMessage = "Project ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Project ID is required")]
    [Column("projectId")]
    [JsonProperty("projectId")]
    public int ProjectId { get; set; }

    [Column("employeeId")]
    [JsonProperty("employeeId")]
    public int? EmployeeId { get; set; } = UnassignedEmployeeId;

    [JsonIgnore] public TaskStatus? Status { get; set; }

    [JsonIgnore] public Project? Project { get; set; }
    [JsonIgnore] public Employee? Employee { get; set; }

    [JsonIgnore] public ICollection<Message> Messages { get; set; } = new List<Message>();
}