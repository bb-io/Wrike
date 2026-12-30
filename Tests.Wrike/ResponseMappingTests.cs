using Apps.Wrike.Webhooks;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;
using Newtonsoft.Json.Linq;

namespace Tests.Wrike;

[TestClass]
public class ResponseMappingTests
{
    [TestMethod]
    public async Task StatusOutputKeepsDeliveryIdAndOmitsFilterData()
    {
        var request = new WebhookRequest
        {
            Headers = new Dictionary<string, string> { ["Idempotency-Key"] = "delivery" },
            Body = """
                [{"eventType":"TaskStatusChanged","taskId":"task","oldCustomStatusId":"old","customStatusId":"new",
                  "fields":{"customFields":[{"id":"internal","value":"private"}]}}]
                """
        };
        var response = await new TaskWebhooks(new InvocationContext()).OnTaskStatusChanged(request, new(), new());
        var item = response.Result!.Single();
        Assert.AreEqual("delivery", item.DeliveryId);
        Assert.AreEqual("old", item.OldCustomStatusId);
        Assert.AreEqual("new", item.CustomStatusId);
        Assert.IsNull(JObject.FromObject(item).GetValue("fields", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public void TaskMapsNestedValuesDatesAndMetadata()
    {
        var dto = JsonConvert.DeserializeObject<Envelope<TaskDto>>("""
            {"data":[{"id":"task","customFields":[{"id":"field","value":"Page"}],
              "metadata":[{"key":"source","value":"en"}],"dates":{"duration":90}}]}
            """)!;
        var task = dto.Data.Single().ToResponse();
        Assert.AreEqual("task", task.TaskId);
        Assert.AreEqual("field", task.CustomFields.Single().CustomFieldId);
        Assert.AreEqual("Page", task.CustomFields.Single().Value);
        Assert.AreEqual("en", task.Metadata.Single().Value);
        Assert.AreEqual(90, task.Dates?.Duration);
    }

    [TestMethod]
    public void FormMapsIdsAtEveryLevel()
    {
        var form = JsonConvert.DeserializeObject<RequestFormDto>("""
            {"id":"form","pages":[{"id":"page","fields":[{"id":"field","items":[{"id":"item"}]}]}]}
            """)!.ToResponse();
        Assert.AreEqual("form", form.RequestFormId);
        var page = form.Pages.Single();
        Assert.AreEqual("page", page.PageId);
        var field = page.Fields.Single();
        Assert.AreEqual("field", field.FieldId);
        Assert.AreEqual("item", field.Items.Single().ItemId);
    }

    [TestMethod]
    public void BatchKeepsJobStateAndRawOperationResults()
    {
        var batch = JsonConvert.DeserializeObject<JobDto>("""
            {"id":"job","status":"Completed","progressPercent":100,"result":[{"id":"created"}]}
            """)!.ToResponse();
        Assert.AreEqual("job", batch.JobId);
        Assert.AreEqual("Completed", batch.Status);
        Assert.AreEqual(100d, batch.ProgressPercent);
        Assert.AreEqual("created", (string?)JArray.Parse(batch.ResultJson!)[0]["id"]);
    }
}
