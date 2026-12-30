namespace Apps.Wrike.Models.Dtos;

internal class FormItemDto
{
    [JsonProperty("id")]
    public string ItemId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;
}
