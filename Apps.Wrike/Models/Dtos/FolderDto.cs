namespace Apps.Wrike.Models.Dtos;

internal class FolderDto
{
    [JsonProperty("id")]
    public string FolderId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("childIds")]
    public List<string> ChildIds { get; set; } = [];
}
