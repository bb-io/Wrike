namespace Apps.Wrike.Models.Responses;

public class CommentResponse
{
    [Display("Comment ID")]
    public string CommentId { get; set; } = string.Empty;

    [Display("Text")]
    public string Text { get; set; } = string.Empty;

    [Display("Author ID")]
    public string AuthorId { get; set; } = string.Empty;

    [Display("Created date")]
    public DateTime? CreatedDate { get; set; }
}
