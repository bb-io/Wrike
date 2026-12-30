using Apps.Wrike.Handlers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Tests.Wrike;

[TestClass]
public class CustomFieldsActionsTests : TestBase
{
    private CustomFieldsActions Actions => new(InvocationContext);

    [TestMethod]
    public async Task TextAndClearPreserveUnrelatedCheckbox()
    {
        var text = Setting("SandboxTextFieldId");
        var checkbox = Setting("SandboxCheckboxFieldId");
        await WithTask(async task =>
        {
            const string value = "Brief & scope + \"Korean\" 한국어";
            await Actions.UpdateCheckboxCustomField(new() { TaskId = task, CustomFieldId = checkbox, Value = false });
            await Actions.UpdateTextCustomField(new() { TaskId = task, CustomFieldId = text, Value = value });
            var result = await Actions.GetTextCustomField(new() { TaskId = task, CustomFieldId = text });
            Assert.AreEqual(text, result.CustomFieldId);
            Assert.AreEqual(value, result.Value);

            await Actions.ClearTaskCustomField(new() { TaskId = task, CustomFieldId = text });
            Assert.IsNull((await Actions.GetTextCustomField(new() { TaskId = task, CustomFieldId = text })).Value);
            Assert.AreEqual(false, (await Actions.GetCheckboxCustomField(new() { TaskId = task, CustomFieldId = checkbox })).Value);
        });
    }

    [TestMethod]
    public async Task CheckboxDistinguishesUnsetTrueAndFalse()
    {
        var id = Setting("SandboxCheckboxFieldId");
        await WithTask(async task =>
        {
            var input = new GetCheckboxCustomFieldRequest { TaskId = task, CustomFieldId = id };
            Assert.IsNull((await Actions.GetCheckboxCustomField(input)).Value);
            foreach (var value in new[] { true, false })
            {
                await Actions.UpdateCheckboxCustomField(new() { TaskId = task, CustomFieldId = id, Value = value });
                Assert.AreEqual(value, (await Actions.GetCheckboxCustomField(input)).Value);
            }
        });
    }

    [TestMethod]
    public async Task NumberRoundTripsFractionAndZero()
    {
        var id = Setting("SandboxNumberFieldId");
        await WithTask(async task =>
        {
            var input = new GetNumberCustomFieldRequest { TaskId = task, CustomFieldId = id };
            Assert.IsNull((await Actions.GetNumberCustomField(input)).Value);
            foreach (var value in new[] { 12.75, 0 })
            {
                await Actions.UpdateNumberCustomField(new() { TaskId = task, CustomFieldId = id, Value = value });
                Assert.AreEqual(value, (await Actions.GetNumberCustomField(input)).Value);
            }
        });
    }

    [TestMethod]
    public async Task DateRoundTripsDayAndUtcTime()
    {
        var id = Setting("SandboxDateFieldId");
        await WithTask(async task =>
        {
            var input = new GetDateCustomFieldRequest { TaskId = task, CustomFieldId = id };
            Assert.IsNull((await Actions.GetDateCustomField(input)).Value);
            var date = new DateTime(2027, 2, 8, 10, 30, 0, DateTimeKind.Utc);
            foreach (var value in new[] { date.Date, date })
            {
                await Actions.UpdateDateCustomField(new() { TaskId = task, CustomFieldId = id, Value = value });
                var result = await Actions.GetDateCustomField(input);
                Assert.AreEqual(value, result.Value);
                Assert.AreEqual(DateTimeKind.Utc, result.Value?.Kind);
            }
        });
    }

    [TestMethod]
    public async Task SingleSelectUsesPickerAndRejectsWrongFieldType()
    {
        var id = Setting("SandboxSingleSelectFieldId");
        var options = await Choices(id);
        Assert.IsTrue(options.Count > 0);
        await WithTask(async task =>
        {
            await Actions.UpdateSingleSelectCustomField(new() { TaskId = task, CustomFieldId = id, Value = options[0] });
            await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() =>
                Actions.UpdateTextCustomField(new() { TaskId = task, CustomFieldId = id, Value = "wrong type" }));
            var result = await Actions.GetSingleSelectCustomField(new() { TaskId = task, CustomFieldId = id });
            Assert.AreEqual(options[0], result.Value);
        });
    }

    [TestMethod]
    public async Task MultiSelectAppendsDeduplicatesReplacesAndClears()
    {
        var id = Setting("SandboxMultiSelectFieldId");
        var options = await Choices(id);
        Assert.IsTrue(options.Count >= 2, "Choose a multi-select field with at least two options.");
        await WithTask(async task =>
        {
            var input = new GetMultiSelectCustomFieldRequest { TaskId = task, CustomFieldId = id };
            var update = new UpdateMultiSelectCustomFieldRequest { TaskId = task, CustomFieldId = id, Values = [options[0]] };
            await Actions.UpdateMultiSelectCustomField(update);
            update.AddOnUpdate = true;
            update.Values = [options[1], options[1]];
            await Actions.UpdateMultiSelectCustomField(update);
            CollectionAssert.AreEquivalent(options.Take(2).ToList(), (await Actions.GetMultiSelectCustomField(input)).SelectedValues);
            update.AddOnUpdate = null;
            await Actions.UpdateMultiSelectCustomField(update);
            CollectionAssert.AreEqual(new[] { options[1] }, (await Actions.GetMultiSelectCustomField(input)).SelectedValues);
            await Actions.ClearTaskCustomField(new() { TaskId = task, CustomFieldId = id });
            Assert.AreEqual(0, (await Actions.GetMultiSelectCustomField(input)).SelectedValues.Count);
        });
    }

    [TestMethod]
    public async Task PeopleReturnsIdsAndMatchingNamesWithoutDuplicates()
    {
        var id = Setting("SandboxPeopleFieldId");
        var user = Setting("SandboxUserId");
        await WithTask(async task =>
        {
            var input = new GetPeopleCustomFieldRequest { TaskId = task, CustomFieldId = id };
            Assert.AreEqual(0, (await Actions.GetPeopleCustomField(input)).UserIds.Count);
            var update = new UpdatePeopleCustomFieldRequest { TaskId = task, CustomFieldId = id, UserIds = [user] };
            await Actions.UpdatePeopleCustomField(update);
            update.AddOnUpdate = true;
            await Actions.UpdatePeopleCustomField(update);
            var result = await Actions.GetPeopleCustomField(input);
            CollectionAssert.AreEqual(new[] { user }, result.UserIds);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.UserNames.Single()));
        });
    }

    [TestMethod]
    public async Task FieldPickerFiltersBySpaceTypeAndSearchTerm()
    {
        var multiId = Setting("SandboxMultiSelectFieldId");
        foreach (var space in new[] { new SpaceIdentifier(), new SpaceIdentifier { SpaceId = Setting("SandboxSpaceId") } })
        {
            var handler = new UpdateMultiSelectCustomFieldHandler(InvocationContext, space);
            var matches = await handler.GetDataAsync(new() { SearchString = multiId }, CancellationToken.None);
            Assert.AreEqual(multiId, matches.Single().Value);
            var wrongType = await handler.GetDataAsync(new() { SearchString = Setting("SandboxTextFieldId") }, CancellationToken.None);
            Assert.IsFalse(wrongType.Any());
        }
    }

    [DataTestMethod]
    [DataRow(nameof(CustomFieldsActions.GetTextCustomField), "SandboxTextFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateTextCustomField), "SandboxTextFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetNumberCustomField), "SandboxNumberFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateNumberCustomField), "SandboxNumberFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetDateCustomField), "SandboxDateFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateDateCustomField), "SandboxDateFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetCheckboxCustomField), "SandboxCheckboxFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateCheckboxCustomField), "SandboxCheckboxFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetSingleSelectCustomField), "SandboxSingleSelectFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateSingleSelectCustomField), "SandboxSingleSelectFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetMultiSelectCustomField), "SandboxMultiSelectFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdateMultiSelectCustomField), "SandboxMultiSelectFieldId")]
    [DataRow(nameof(CustomFieldsActions.GetPeopleCustomField), "SandboxPeopleFieldId")]
    [DataRow(nameof(CustomFieldsActions.UpdatePeopleCustomField), "SandboxPeopleFieldId")]
    [DataRow(nameof(CustomFieldsActions.ClearTaskCustomField), "SandboxTextFieldId")]
    public async Task ActionPickerOffersMatchingField(string action, string fieldSetting)
    {
        var method = typeof(CustomFieldsActions).GetMethod(action)!;
        var input = method.GetParameters().Single().ParameterType;
        var field = input.GetProperty("CustomFieldId")!;
        var source = field.GetCustomAttributesData().Single(x => x.AttributeType == typeof(Blackbird.Applications.Sdk.Common.Dynamic.DataSourceAttribute));
        var handlerType = (Type)source.ConstructorArguments.Single().Value!;
        var parent = new SpaceIdentifier { SpaceId = Setting("SandboxSpaceId") };
        var handler = (IAsyncDataSourceItemHandler)Activator.CreateInstance(handlerType, InvocationContext, parent)!;
        var id = Setting(fieldSetting);
        var matches = await handler.GetDataAsync(new() { SearchString = id }, CancellationToken.None);
        Assert.AreEqual(id, matches.Single().Value);
    }

    private async Task<List<string>> Choices(string id)
    {
        var handler = new FieldOptionHandler(InvocationContext, new CustomFieldIdentifier { CustomFieldId = id });
        var choices = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);
        return choices.Select(x => x.Value).ToList();
    }

    private async Task WithTask(Func<string, Task> check)
    {
        var tasks = new TaskActions(InvocationContext);
        var task = await tasks.CreateTask(new() { FolderId = Setting("SandboxFolderId"), Title = $"Blackbird field test {Guid.NewGuid():N}" });
        TestContext.WriteLine($"Disposable task {task.TaskId}");
        try
        {
            await check(task.TaskId);
        }
        finally
        {
            await tasks.DeleteTask(new() { TaskId = task.TaskId });
        }
    }
}
