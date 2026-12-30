namespace Apps.Wrike.Models.Responses;

public class ApprovalResponse
{
    [Display("Approval ID")]
    public string ApprovalId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Status")]
    public string Status { get; set; } = string.Empty;

    [Display("Task ID")]
    public string? TaskId { get; set; }

    [Display("Due date")]
    public DateTime? DueDate { get; set; }

    [Display("Attachment IDs")]
    public List<string> AttachmentIds { get; set; } = [];
    [Display("Decisions")]
    public List<ApprovalDecisionResponse> Decisions { get; set; } = [];
}
