namespace Copter.Models;

using System;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

public class Message : BaseModel
{
    [JsonPropertyName("messageId")] public int MessageId { get; set; }

    [JsonPropertyName("messageText")] public string MessageText { get; set; } = string.Empty;

    [JsonPropertyName("sendDate")] public DateTime SendDate { get; set; }

    [JsonPropertyName("taskId")] public int TaskId { get; set; }

    [JsonIgnore] public Task? Task { get; set; }
}