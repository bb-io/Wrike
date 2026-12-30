namespace Apps.Wrike.Models.Dtos;

internal class MetadataDto
{
    [JsonProperty("key")]
    public string Key { get; set; } = string.Empty;

    [JsonProperty("value")]
    public string? Value { get; set; }
}
