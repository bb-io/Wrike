namespace Apps.Wrike.Models.Responses;

public class FormPageResponse
{
    [Display("Page ID")]
    public string PageId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Fields")]
    public List<FormFieldResponse> Fields { get; set; } = [];
}
