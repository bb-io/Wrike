namespace Apps.Wrike.Models.Dtos;

internal class ApprovalDecisionDto
{
    [JsonProperty("approverId")]
    public string ApproverId { get; set; } = string.Empty;

    [JsonProperty("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("comment")]
    public string? Comment { get; set; }

    [JsonProperty("updatedDate")]
    public DateTime? UpdatedDate { get; set; }
}
