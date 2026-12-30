namespace Apps.Wrike.Models.Dtos;

internal class GroupDto
{
    [JsonProperty("id")]
    public string GroupId { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("memberIds")]
    public List<string> MemberIds { get; set; } = [];
}
