namespace Apps.Wrike.Models.Dtos;

internal class SpaceDto
{
    [JsonProperty("id")]
    public string SpaceId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("archived")]
    public bool Archived { get; set; }
}
