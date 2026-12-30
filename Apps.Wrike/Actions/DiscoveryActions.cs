namespace Apps.Wrike.Actions;

[ActionList("Discovery")]
public class DiscoveryActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Search spaces", Description = "Search spaces.")]
    public async Task<SearchSpaceResponse> SearchSpaces()
    {
        var spaces = await Client.Paginate<SpaceDto>(() => new RestRequest("spaces"), false);
        return new() { Spaces = spaces.ConvertAll(x => x.ToResponse()) };
    }

    [Action("Search folders", Description = "Find folders by name in a space, or across the accessible account.")]
    public async Task<SearchFolderResponse> SearchFolders([ActionParameter] FolderSearchRequest input)
    {
        var endpoint = string.IsNullOrWhiteSpace(input.SpaceId)
            ? "folders"
            : $"spaces/{InputValidator.Id(input.SpaceId, "Space ID")}/folders";
        var term = string.IsNullOrWhiteSpace(input.SearchTerm) ? null : input.SearchTerm.Trim();
        var folders = await Client.Paginate<FolderDto>(
            () => new RestRequest(endpoint).Optional("title", term),
            supportsPaging: term is not null,
            failOnLimit: true);
        return new() { Folders = folders.ConvertAll(x => x.ToResponse()) };
    }

    [Action("Search workflows", Description = "Search workflows.")]
    public async Task<SearchWorkflowResponse> SearchWorkflows([ActionParameter] SpaceIdentifier input)
    {
        var workflows = await Client.Paginate<WorkflowDto>(() => new RestRequest($"spaces/{InputValidator.Id(input.SpaceId, "Space ID")}/workflows"), false);
        return new() { Workflows = workflows.ConvertAll(x => x.ToResponse()) };
    }

    [Action("Search users", Description = "Search users.")]
    public async Task<SearchContactResponse> SearchUsers()
    {
        var contacts = await Client.Paginate<ContactDto>(() => new RestRequest("contacts").Optional("types", new[] { "Person" }), false);
        return new() { Contacts = contacts.ConvertAll(x => x.ToResponse()) };
    }
}
