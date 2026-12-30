namespace Apps.Wrike.Models.Dtos;

internal class FormPageDto
{
    [JsonProperty("id")]
    public string PageId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("fields")]
    public List<FormFieldDto> Fields { get; set; } = [];
}
