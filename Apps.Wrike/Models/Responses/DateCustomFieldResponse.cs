namespace Apps.Wrike.Models.Responses;

public class DateCustomFieldResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public DateTime? Value { get; set; }
}
