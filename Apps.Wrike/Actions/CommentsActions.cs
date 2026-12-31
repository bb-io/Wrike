using System.Net;

namespace Apps.Wrike.Actions;

[ActionList("Comments")]
public class CommentsActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Search comments", Description = "Search comments.")]
    public async Task<SearchCommentResponse> SearchComments([ActionParameter] TaskIdentifier input)
    {
        var comments = await Client.Paginate<CommentDto>(() => new RestRequest($"tasks/{InputValidator.Id(input.TaskId, "Task ID")}/comments").Optional("plainText", true), false);
        return new() { Comments = comments.ConvertAll(x => x.ToResponse()) };
    }

    [Action("Create comment", Description = "Create comment.")]
    public async Task<CommentResponse> CreateComment([ActionParameter] CommentCreateRequest input)
    {
        InputValidator.Required(input.Text, "Text");
        var text = input.Text;
        var plainText = input.PlainText ?? true;
        if (plainText && text.AsSpan().ContainsAny('\r', '\n'))
        {
            // Wrike collapses raw newlines. Only the generated breaks should be markup.
            text = WebUtility.HtmlEncode(text).ReplaceLineEndings("<br>");
            plainText = false;
        }

        var request = new RestRequest($"tasks/{InputValidator.Id(input.TaskId, "Task ID")}/comments", Method.Post)
            .Optional("text", text)
            .Optional("plainText", plainText);
        var result = await Client.ExecuteWithErrorHandling<Envelope<CommentDto>>(request);
        return result.Data.First().ToResponse();
    }

    [Action("Update comment", Description = "Update comment.")]
    public async Task<CommentResponse> UpdateComment([ActionParameter] CommentUpdateRequest input)
    {
        InputValidator.Required(input.Text, "Text");
        var result = await Client.ExecuteWithErrorHandling<Envelope<CommentDto>>(new RestRequest($"comments/{InputValidator.Id(input.CommentId, "Comment ID")}", Method.Put).Optional("text", input.Text).Optional("plainText", input.PlainText ?? true));
        return result.Data.First().ToResponse();
    }

    [Action("Delete comment", Description = "Delete comment.")]
    public async Task DeleteComment([ActionParameter] CommentIdentifier input)
    {
        await Client.ExecuteWithErrorHandling(new RestRequest($"comments/{InputValidator.Id(input.CommentId, "Comment ID")}", Method.Delete));
    }
}
