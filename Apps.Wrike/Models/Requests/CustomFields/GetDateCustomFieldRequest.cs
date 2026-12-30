namespace Apps.Wrike.Models.Requests;

public class GetDateCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetDateCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
