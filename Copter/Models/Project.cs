using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using System.Collections.Generic;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Project")]
public class Project : BaseModel
{
    [PrimaryKey("projectId")]
    [JsonProperty("projectId")]
    [Key]
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Project title is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 200 characters")]
    [Column("title")]
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Status ID is required")]
    [Column("statusId")]
    [JsonProperty("statusId")]
    public int StatusId { get; set; }

    [Range(0, 100, ErrorMessage = "Percentage complete must be between 0 and 100")]
    [Column("percentageComplete")]
    [JsonProperty("percentageComplete")]
    public int PercentageComplete { get; set; }

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    [Column("description")]
    [JsonProperty("description")]
    public string? Description { get; set; }

    [Column("startDate")]
    [JsonProperty("startDate")]
    public DateTime? StartDate { get; set; }

    [Column("completionDate")]
    [JsonProperty("completionDate")]
    public DateTime? CompletionDate { get; set; }

    [JsonIgnore]
    public ProjectStatus? Status { get; set; }

    [JsonIgnore]
    public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();

    [JsonIgnore]
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}