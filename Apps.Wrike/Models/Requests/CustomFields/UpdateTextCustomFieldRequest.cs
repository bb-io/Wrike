namespace Apps.Wrike.Models.Requests;

public class UpdateTextCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateTextCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    public string Value { get; set; } = string.Empty;
}
