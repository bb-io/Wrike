namespace Apps.Wrike.Models.Requests;

public class GetMultiSelectCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetMultiSelectCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
