namespace Apps.Wrike.Models.Dtos;

internal class FormSubmitDto
{
    [JsonProperty("formId")]
    public string RequestFormId { get; set; } = string.Empty;

    [JsonProperty("taskId")]
    public string? TaskId { get; set; }

    [JsonProperty("projectId")]
    public string? ProjectId { get; set; }
}
