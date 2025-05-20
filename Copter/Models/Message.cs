using Supabase.Postgrest.Attributes;

namespace Copter.Models;

using System;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

[Table("Message")]
public class Message : BaseModel
{
    [PrimaryKey("messageId")] public int MessageId { get; set; }

    [Column("messageText")] public string MessageText { get; set; } = string.Empty;

    [Column("sendDate")] public DateTime SendDate { get; set; }

    [Column("taskId")] public int TaskId { get; set; }

    [JsonIgnore] public Task? Task { get; set; }
}