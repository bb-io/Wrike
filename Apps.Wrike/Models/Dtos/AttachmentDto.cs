namespace Apps.Wrike.Models.Dtos;

internal class AttachmentDto
{
    [JsonProperty("id")]
    public string AttachmentId { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("contentType")]
    public string? ContentType { get; set; }

    [JsonProperty("size")]
    public long Size { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string? Url { get; set; }
}
