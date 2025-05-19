namespace Copter.Models;

using System;

public class Message
{
    public int MessageId { get; set; }
    public string MessageText { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
    public int TaskId { get; set; }

    public Task? Task { get; set; }
}