namespace Apps.Wrike.Models.Requests;

public class GetSingleSelectCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetSingleSelectCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
