namespace Apps.Wrike.Models.Responses;

public class ApprovalDecisionResponse
{
    [Display("Approver ID")]
    public string ApproverId { get; set; } = string.Empty;

    [Display("Status")]
    public string Status { get; set; } = string.Empty;

    [Display("Comment")]
    public string? Comment { get; set; }

    [Display("Updated date")]
    public DateTime? UpdatedDate { get; set; }
}
