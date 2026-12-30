using Apps.Wrike.Webhooks;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;
using Newtonsoft.Json;

namespace Tests.Wrike;

[TestClass]
public class TaskStatusEventFilterTests
{
    [TestMethod]
    public async Task TargetStatusFiltersEachEventByNewStatus()
    {
        var webhook = new TaskWebhooks(new InvocationContext());
        var request = new WebhookRequest { Body = "[{\"eventType\":\"TaskStatusChanged\",\"taskId\":\"1\",\"oldCustomStatusId\":\"target\",\"customStatusId\":\"other\"},{\"eventType\":\"TaskStatusChanged\",\"taskId\":\"2\",\"customStatusId\":\"target\"}]" };
        var response = await webhook.OnTaskStatusChanged(request, new EventInput(), new TaskStatusEventFilters { TargetStatusId = "target" });
        Assert.AreEqual("2", response.Result!.Single().TaskId);
    }

    [TestMethod]
    public async Task NoMatchReturnsPreflightAndNoFiltersPreserveEvents()
    {
        var webhook = new TaskWebhooks(new InvocationContext());
        var request = new WebhookRequest { Body = "[{\"eventType\":\"TaskStatusChanged\",\"taskId\":\"1\",\"customStatusId\":\"new\"}]" };
        var noMatch = await webhook.OnTaskStatusChanged(request, new EventInput(), new TaskStatusEventFilters { TargetStatusId = "other" });
        Assert.IsNull(noMatch.Result);
        Assert.AreEqual(WebhookRequestType.Preflight, noMatch.ReceivedWebhookRequestType);
        var unfiltered = await webhook.OnTaskStatusChanged(request, new EventInput(), new TaskStatusEventFilters());
        Assert.AreEqual("1", unfiltered.Result!.Single().TaskId);
    }

    [TestMethod]
    public async Task CustomFieldRequiresBothInputs()
    {
        var webhook = new TaskWebhooks(new InvocationContext());
        var request = new WebhookRequest { Body = "[]" };
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => webhook.OnTaskStatusChanged(request, new EventInput { CustomFieldId = "field" }, new TaskStatusEventFilters()));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => webhook.OnTaskStatusChanged(request, new EventInput(), new TaskStatusEventFilters { CustomFieldValue = "value" }));
    }

    [DataTestMethod]
    [DataRow("Text", "Czech", "Czech", true)]
    [DataRow("Text", "Czech language", "Czech", false)]
    [DataRow("Text", "[\"Czech\"]", "Czech", false)]
    [DataRow("Text", "Czech", "CZECH", true)]
    [DataRow("DropDown", "Czech", "czech", true)]
    [DataRow("Multiple", "[\"Czech\",\"Swedish\"]", "sWeDiSh", true)]
    [DataRow("Multiple", "[\"Czech\",\"Swedish\"]", "Czech", true)]
    [DataRow("Multiple", "[\"Czech\",\"Swedish\"]", "Cze", false)]
    [DataRow("Multiple", "[]", "Czech", false)]
    [DataRow("Text", null, "Czech", false)]
    public void FieldMatchingUsesExactValuesAndMultiSelectMembership(string type, string? value, string expected, bool matches)
        => Assert.AreEqual(matches, TaskWebhooks.MatchesField(EventWithValue(value), "field", type, expected));

    private static TaskEventDto EventWithValue(string? value) => new()
    {
        Fields = new() { CustomFields = [new() { CustomFieldId = "field", Value = value }] }
    };

    [TestMethod]
    public void MalformedMultiSelectIsAnError()
        => Assert.ThrowsException<PluginApplicationException>(() => TaskWebhooks.MatchesField(EventWithValue("not json"), "field", "Multiple", "Czech"));

    [TestMethod]
    public void BatchMatchesEnrichedValuesAndTreatsAnUnsetFieldAsNoMatch()
    {
        var events = JsonConvert.DeserializeObject<List<TaskEventDto>>("""
            [{"taskId":"1","fields":{"customFields":[{"id":"field","value":"[\"Czech\",\"Swedish\"]"}]}},
             {"taskId":"2","fields":{"customFields":[{"id":"field","value":"[\"French\"]"}]}},
             {"taskId":"4","fields":{"customFields":[]}}]
            """)!;
        var result = events.Where(item => TaskWebhooks.MatchesField(item, "field", "Multiple", "Czech"));
        CollectionAssert.AreEqual(new[] { "1" }, result.Select(x => x.TaskId).ToArray());
    }

    [TestMethod]
    public void MissingEnrichedFieldsIsAnError()
    {
        Assert.ThrowsException<PluginApplicationException>(() => TaskWebhooks.MatchesField(new(), "field", "Text", "Czech"));
    }
}
