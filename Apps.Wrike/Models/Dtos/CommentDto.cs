namespace Apps.Wrike.Models.Dtos;

internal class CommentDto
{
    [JsonProperty("id")]
    public string CommentId { get; set; } = string.Empty;

    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    [JsonProperty("authorId")]
    public string AuthorId { get; set; } = string.Empty;

    [JsonProperty("createdDate")]
    public DateTime? CreatedDate { get; set; }
}
