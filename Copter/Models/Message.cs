using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using Supabase.Postgrest.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Message")]
public class Message : BaseModel
{
    private static readonly int? UnassignedEmployeeId = 0;

    [PrimaryKey("messageId")]
    [JsonProperty("messageId")]
    [Key]
    public int MessageId { get; set; }

    [Required(ErrorMessage = "Message text is required")]
    [StringLength(1000, MinimumLength = 2, ErrorMessage = "Message text must be between 2 and 1000 characters")]
    [Column("messageText")]
    [JsonProperty("messageText")]
    public string MessageText { get; set; } = string.Empty;

    [Required(ErrorMessage = "Send date is required")]
    [Column("sendDate")]
    [JsonProperty("sendDate")]
    public DateTime SendDate { get; set; }

    [Required(ErrorMessage = "Task ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Task ID is required")]
    [Column("taskId")]
    [JsonProperty("taskId")]
    public int TaskId { get; set; }

    [Column("employeeId")]
    [JsonProperty("employeeId")]
    public int? EmployeeId { get; set; } = UnassignedEmployeeId;


    [JsonIgnore] public Task? Task { get; set; }
}