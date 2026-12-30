namespace Apps.Wrike.Models.Responses;

public class FieldValueResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public string? Value { get; set; }
}
