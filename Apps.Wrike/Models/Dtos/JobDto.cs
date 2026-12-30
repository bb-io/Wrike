namespace Apps.Wrike.Models.Dtos;

internal class JobDto
{
    [JsonProperty("id")]
    public string JobId { get; set; } = string.Empty;

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("errorMessage")]
    public string? ErrorMessage { get; set; }

    [JsonProperty("progressPercent")]
    public double? ProgressPercent { get; set; }

    [JsonProperty("result")]
    public object? Result { get; set; }
}
