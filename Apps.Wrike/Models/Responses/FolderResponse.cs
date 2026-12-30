namespace Apps.Wrike.Models.Responses;

public class FolderResponse
{
    [Display("Folder ID")]
    public string FolderId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Child IDs")]
    public List<string> ChildIds { get; set; } = [];
}
