namespace Apps.Wrike.Models.Responses;

public class AttachmentResponse
{
    [Display("Attachment ID")]
    public string AttachmentId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Content type")]
    public string? ContentType { get; set; }

    [Display("Size")]
    public long Size { get; set; }

    [Display("Type")]
    public string Type { get; set; } = string.Empty;

    [Display("URL")]
    public string? Url { get; set; }
}
