namespace Apps.Wrike.Models.Responses;

public class JobResponse
{
    [Display("Job ID")]
    public string JobId { get; set; } = string.Empty;

    [Display("Status")]
    public string Status { get; set; } = string.Empty;

    [Display("Error message")]
    public string? ErrorMessage { get; set; }

    [Display("Progress percent")]
    public double? ProgressPercent { get; set; }
}
