namespace Apps.Wrike.Models.Requests;

public class UpdatePeopleCustomFieldRequest : TaskIdentifier
{
    [Display("Custom field ID")]
    [DataSource(typeof(UpdatePeopleCustomFieldHandler))]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("User IDs")]
    [DataSource(typeof(UserHandler))]
    public List<string> UserIds { get; set; } = [];

    [Display("Add on update", Description = "Keep existing selections and add new ones. By default, replace all selections.")]
    public bool? AddOnUpdate { get; set; }
}
