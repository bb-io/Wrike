namespace Apps.Wrike.Models.Responses;

public class GroupResponse
{
    [Display("Group ID")]
    public string GroupId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Member IDs")]
    public List<string> MemberIds { get; set; } = [];
}
