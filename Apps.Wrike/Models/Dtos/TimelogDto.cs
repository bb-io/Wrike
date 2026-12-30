namespace Apps.Wrike.Models.Dtos;

internal class TimelogDto
{
    [JsonProperty("id")]
    public string TimelogId { get; set; } = string.Empty;

    [JsonProperty("taskId")]
    public string TaskId { get; set; } = string.Empty;

    [JsonProperty("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonProperty("hours")]
    public double Hours { get; set; }

    [JsonProperty("trackedDate")]
    public DateTime TrackedDate { get; set; }

    [JsonProperty("comment")]
    public string Comment { get; set; } = string.Empty;
}
