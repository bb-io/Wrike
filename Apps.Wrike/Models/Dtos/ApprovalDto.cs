namespace Apps.Wrike.Models.Dtos;

internal class ApprovalDto
{
    [JsonProperty("id")]
    public string ApprovalId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("taskId")]
    public string? TaskId { get; set; }

    [JsonProperty("dueDate")]
    public DateTime? DueDate { get; set; }

    [JsonProperty("attachmentIds")]
    public List<string> AttachmentIds { get; set; } = [];
    [JsonProperty("decisions")]
    public List<ApprovalDecisionDto> Decisions { get; set; } = [];
}
