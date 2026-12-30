namespace Apps.Wrike.Models.Requests;

public class UpdateSingleSelectCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdateSingleSelectCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("Value")]
    [DataSource(typeof(FieldOptionHandler))]
    public string Value { get; set; } = string.Empty;
}
