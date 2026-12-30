namespace Apps.Wrike.Models.Dtos;

internal class FormFieldDto
{
    [JsonProperty("id")]
    public string FieldId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("mandatory")]
    public bool Mandatory { get; set; }

    [JsonProperty("helperText")]
    public string? HelperText { get; set; }

    [JsonProperty("items")]
    public List<FormItemDto> Items { get; set; } = [];
}
