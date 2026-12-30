namespace Apps.Wrike.Models.Dtos;

internal class TaskDatesDto
{
    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("start")]
    public DateTime? Start { get; set; }

    [JsonProperty("due")]
    public DateTime? Due { get; set; }

    [JsonProperty("duration")]
    public int? Duration { get; set; }
}
