namespace Apps.Wrike.Models.Dtos;

internal class TimelogCategoryDto
{
    [JsonProperty("id")]
    public string CategoryId { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
}
