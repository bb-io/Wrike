namespace Apps.Wrike.Models.Responses;

public class SpaceResponse
{
    [Display("Space ID")]
    public string SpaceId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Archived")]
    public bool Archived { get; set; }
}
