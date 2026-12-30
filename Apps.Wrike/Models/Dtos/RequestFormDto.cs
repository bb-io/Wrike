namespace Apps.Wrike.Models.Dtos;

internal class RequestFormDto
{
    [JsonProperty("id")]
    public string RequestFormId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("pages")]
    public List<FormPageDto> Pages { get; set; } = [];
}
