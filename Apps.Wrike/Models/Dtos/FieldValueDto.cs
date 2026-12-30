namespace Apps.Wrike.Models.Dtos;

internal class FieldValueDto
{
    [JsonProperty("id")]
    public string CustomFieldId { get; set; } = string.Empty;

    [JsonProperty("value")]
    public string? Value { get; set; }
}
