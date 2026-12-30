namespace Apps.Wrike.Models.Dtos;

internal class TaskDto
{
    [JsonProperty("id")]
    public string TaskId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("customStatusId")]
    public string? CustomStatusId { get; set; }

    [JsonProperty("permalink")]
    public string Permalink { get; set; } = string.Empty;

    [JsonProperty("parentIds")]
    public List<string> ParentIds { get; set; } = [];

    [JsonProperty("superTaskIds")]
    public List<string> SuperTaskIds { get; set; } = [];

    [JsonProperty("subTaskIds")]
    public List<string> SubTaskIds { get; set; } = [];

    [JsonProperty("responsibleIds")]
    public List<string> ResponsibleIds { get; set; } = [];

    [JsonProperty("customFields")]
    public List<FieldValueDto> CustomFields { get; set; } = [];

    [JsonProperty("metadata")]
    public List<MetadataDto> Metadata { get; set; } = [];

    [JsonProperty("dates")]
    public TaskDatesDto? Dates { get; set; }

    [JsonProperty("createdDate")]
    public DateTime? CreatedDate { get; set; }

    [JsonProperty("updatedDate")]
    public DateTime? UpdatedDate { get; set; }
}
