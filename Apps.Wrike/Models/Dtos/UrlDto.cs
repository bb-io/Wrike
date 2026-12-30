namespace Apps.Wrike.Models.Dtos;

internal class UrlDto
{
    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;
}
