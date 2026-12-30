namespace Apps.Wrike.Models.Dtos;

internal class StatusDto
{
    [JsonProperty("id")]
    public string CustomStatusId { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("group")]
    public string Group { get; set; } = string.Empty;

    [JsonProperty("hidden")]
    public bool Hidden { get; set; }
}
