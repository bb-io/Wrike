namespace Apps.Wrike.Models.Dtos;

internal class FieldOptionDto
{
    [JsonProperty("value")]
    public string Value { get; set; } = string.Empty;

    [JsonProperty("color")]
    public string? Color { get; set; }
}
