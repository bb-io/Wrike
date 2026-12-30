namespace Apps.Wrike.Models.Responses;

public class PeopleCustomFieldResponse
{
    [Display("Custom field ID")]
    public string CustomFieldId { get; set; } = string.Empty;

    [Display("User IDs")]
    public List<string> UserIds { get; set; } = [];

    [Display("User names")]
    public List<string> UserNames { get; set; } = [];
}
