namespace Apps.Wrike.Models.Requests;

public class GetPeopleCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(GetPeopleCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;
}
