using System.Net;
using Apps.Wrike.Api;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.Wrike.Webhooks;

[WebhookList("Tasks")]
public class TaskWebhooks(InvocationContext invocationContext) : BaseInvocable(invocationContext), IAsyncWebhookHandler
{
    [Webhook("On task created", typeof(TaskCreatedHandler), Description = "Receive task-creation events in a selected space.")]
    [MultipleEvents]
    public Task<WebhookResponse<List<TaskEventResponse>>> OnTaskCreated(WebhookRequest request, [WebhookParameter(true)] EventInput input)
        => Handle(request, input, "TaskCreated");

    [Webhook("On task status changed", typeof(TaskStatusHandler), Description = "Receive task-status changes in a selected space.")]
    [MultipleEvents]
    public Task<WebhookResponse<List<TaskEventResponse>>> OnTaskStatusChanged(WebhookRequest request, [WebhookParameter(true)] TaskStatusEventFilters filters)
        => Handle(request, new EventInput { SpaceId = filters.SpaceId, CustomFieldId = filters.CustomFieldId }, "TaskStatusChanged", filters);

    [Webhook("On task custom field changed", typeof(TaskCustomFieldHandler), Description = "Receive custom-field changes in a selected space.")]
    [MultipleEvents]
    public Task<WebhookResponse<List<TaskEventResponse>>> OnTaskCustomFieldChanged(WebhookRequest request, [WebhookParameter(true)] EventInput input)
        => Handle(request, input, "TaskCustomFieldChanged");

    private async Task<WebhookResponse<List<TaskEventResponse>>> Handle(WebhookRequest request, EventInput input, string topic, TaskStatusEventFilters? filters = null)
    {
        var body = request.Body?.ToString() ?? string.Empty;
        var matching = body.TrimStart().StartsWith('[')
            ? InputValidator.Json<List<TaskEventDto>>(body, "Webhook body")
            : new List<TaskEventDto> { InputValidator.Json<TaskEventDto>(body, "Webhook body") };
        matching.RemoveAll(x => x.EventType != topic);
        if (topic == "TaskCustomFieldChanged" && !string.IsNullOrWhiteSpace(input.CustomFieldId))
            matching.RemoveAll(x => x.CustomFieldId != input.CustomFieldId);

        if (filters != null)
            await ApplyStatusFilters(matching, input.CustomFieldId, filters);

        if (matching.Count > 100)
            throw new PluginApplicationException("Wrike delivered more than 100 matching events in one notification. Narrow the webhook scope; no events were silently dropped.");

        var deliveryId = request.Headers?.FirstOrDefault(h => h.Key.Equals("Idempotency-Key", StringComparison.OrdinalIgnoreCase)).Value;
        if (string.IsNullOrEmpty(deliveryId))
            deliveryId = null;

        return new WebhookResponse<List<TaskEventResponse>>
        {
            HttpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK),
            Result = matching.Count == 0 ? null : matching.ConvertAll(item => item.ToResponse(deliveryId)),
            ReceivedWebhookRequestType = matching.Count == 0 ? WebhookRequestType.Preflight : WebhookRequestType.Default
        };
    }

    private async Task ApplyStatusFilters(List<TaskEventDto> events, string? fieldId, TaskStatusEventFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.TargetStatusId))
            events.RemoveAll(x => x.CustomStatusId != filters.TargetStatusId);

        if (string.IsNullOrWhiteSpace(fieldId) != string.IsNullOrEmpty(filters.CustomFieldValue))
            throw new PluginMisconfigurationException("Set both Custom field ID and Custom field value, or leave both empty.");

        if (events.Count == 0 || string.IsNullOrWhiteSpace(fieldId))
            return;

        using var client = new WrikeClient(InvocationContext.AuthenticationCredentialsProviders);
        var request = new RestRequest($"customfields/{InputValidator.Id(fieldId, "Custom field ID")}");
        var fields = await client.ExecuteWithErrorHandling<Envelope<CustomFieldDto>>(request);
        var field = fields.Data.FirstOrDefault(x => x.CustomFieldId == fieldId && !x.Archived);
        if (field is null || field.Type is not ("Text" or "DropDown" or "Multiple"))
            throw new PluginMisconfigurationException("Choose an accessible, active text, single-select or multi-select custom field.");

        events.RemoveAll(item => !MatchesField(item, fieldId, field.Type, filters.CustomFieldValue!));
    }

    internal static bool MatchesField(TaskEventDto item, string fieldId, string type, string expected)
    {
        var values = item.Fields?.CustomFields
            ?? throw new PluginApplicationException("Wrike did not include custom fields in the status-change notification. Check the webhook subscription and connection access.");
        var actual = values.FirstOrDefault(x => x.CustomFieldId == fieldId)?.Value;
        return type == "Multiple"
            ? CustomFieldValues.Selections(actual).Contains(expected, StringComparer.OrdinalIgnoreCase)
            : string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }
}
