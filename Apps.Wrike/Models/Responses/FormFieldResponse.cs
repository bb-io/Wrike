namespace Apps.Wrike.Models.Responses;

public class FormFieldResponse
{
    [Display("Field ID")]
    public string FieldId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Type")]
    public string Type { get; set; } = string.Empty;

    [Display("Mandatory")]
    public bool Mandatory { get; set; }

    [Display("Helper text")]
    public string? HelperText { get; set; }

    [Display("Items")]
    public List<FormItemResponse> Items { get; set; } = [];
}
