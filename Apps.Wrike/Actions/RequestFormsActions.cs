namespace Apps.Wrike.Actions;

[ActionList("Request forms")]
public class RequestFormsActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Search request forms", Description = "Search request forms.")]
    public async Task<SearchRequestFormResponse> SearchRequestForms([ActionParameter] SpaceIdentifier input)
    {
        var requestForms = await Client.Paginate<RequestFormDto>(() => new RestRequest($"spaces/{InputValidator.Id(input.SpaceId, "Space ID")}/request_forms"), true, pageSize: 100);
        return new() { RequestForms = requestForms.ConvertAll(x => x.ToResponse()) };
    }

    [Action("Get request form", Description = "Get request form.")]
    public async Task<RequestFormResponse> GetRequestForm([ActionParameter] RequestFormIdentifier input)
    {
        var result = await Client.ExecuteWithErrorHandling<Envelope<RequestFormDto>>(new RestRequest($"request_forms/{InputValidator.Id(input.RequestFormId, "Request form ID")}", Method.Get));
        return result.Data.First().ToResponse();
    }

    [Action("Submit request form", Description = "Submit request form.")]
    public async Task<FormSubmitResponse> SubmitRequestForm([ActionParameter] FormSubmitRequest input)
    {
        var result = await Client.ExecuteWithErrorHandling<Envelope<FormSubmitDto>>(new RestRequest($"request_forms/{InputValidator.Id(input.RequestFormId, "Request form ID")}/submit", Method.Post).Optional("formFields", InputValidator.Json<List<Dictionary<string, object>>>(input.AnswersJson, "Answers JSON")));
        return result.Data.First().ToResponse();
    }

    [Action("Create prefilled form URL", Description = "Create prefilled form URL.")]
    public async Task<UrlResponse> CreatePrefilledFormUrl([ActionParameter] FormSubmitRequest input)
    {
        var result = await Client.ExecuteWithErrorHandling<Envelope<UrlDto>>(new RestRequest($"request_forms/{InputValidator.Id(input.RequestFormId, "Request form ID")}/prefill_url", Method.Post).Optional("formFields", InputValidator.Json<List<Dictionary<string, object>>>(input.AnswersJson, "Answers JSON")));
        return result.Data.First().ToResponse();
    }
}
