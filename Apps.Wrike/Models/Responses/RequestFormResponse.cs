namespace Apps.Wrike.Models.Responses;

public class RequestFormResponse
{
    [Display("Request form ID")]
    public string RequestFormId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Pages")]
    public List<FormPageResponse> Pages { get; set; } = [];
}
