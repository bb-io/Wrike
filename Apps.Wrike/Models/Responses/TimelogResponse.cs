namespace Apps.Wrike.Models.Responses;

public class TimelogResponse
{
    [Display("Timelog ID")]
    public string TimelogId { get; set; } = string.Empty;

    [Display("Task ID")]
    public string TaskId { get; set; } = string.Empty;

    [Display("User ID")]
    public string UserId { get; set; } = string.Empty;

    [Display("Hours")]
    public double Hours { get; set; }

    [Display("Tracked date")]
    public DateTime TrackedDate { get; set; }

    [Display("Comment")]
    public string Comment { get; set; } = string.Empty;
}
