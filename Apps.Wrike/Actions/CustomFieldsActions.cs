using System.Globalization;

namespace Apps.Wrike.Actions;

[ActionList("Custom fields")]
public class CustomFieldsActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Get text custom field", Description = "Get the text in a custom field on a task.")]
    public async Task<FieldValueResponse> GetTextCustomField([ActionParameter] GetTextCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.Text);
        return new() { CustomFieldId = input.CustomFieldId, Value = value };
    }

    [Action("Get number custom field", Description = "Get a number, currency amount, percentage or calculated number on a task.")]
    public async Task<NumberCustomFieldResponse> GetNumberCustomField([ActionParameter] GetNumberCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.Number);
        return new() { CustomFieldId = input.CustomFieldId, Value = CustomFieldValues.Number(value) };
    }

    [Action("Get date custom field", Description = "Get a date or calculated date on a task, including the time when available.")]
    public async Task<DateCustomFieldResponse> GetDateCustomField([ActionParameter] GetDateCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.Date);
        return new() { CustomFieldId = input.CustomFieldId, Value = CustomFieldValues.Date(value) };
    }

    [Action("Get checkbox custom field", Description = "Check whether a task's checkbox is selected. An unset field returns no value.")]
    public async Task<CheckboxCustomFieldResponse> GetCheckboxCustomField([ActionParameter] GetCheckboxCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.Checkbox);
        return new() { CustomFieldId = input.CustomFieldId, Value = CustomFieldValues.Checkbox(value) };
    }

    [Action("Get single-select custom field", Description = "Get the option selected in a task's single-select field.")]
    public async Task<FieldValueResponse> GetSingleSelectCustomField([ActionParameter] GetSingleSelectCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.SingleSelect);
        return new() { CustomFieldId = input.CustomFieldId, Value = value };
    }

    [Action("Get multi-select custom field", Description = "Get the options selected in a task's multi-select field.")]
    public async Task<MultiSelectCustomFieldResponse> GetMultiSelectCustomField([ActionParameter] GetMultiSelectCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.MultiSelect);
        return new() { CustomFieldId = input.CustomFieldId, SelectedValues = CustomFieldValues.Selections(value) };
    }

    [Action("Get people custom field", Description = "Get the user IDs and names selected in a task's people field.")]
    public async Task<PeopleCustomFieldResponse> GetPeopleCustomField([ActionParameter] GetPeopleCustomFieldRequest input)
    {
        var value = await Read(input.TaskId, input.CustomFieldId, FieldKind.People);
        var ids = CustomFieldValues.People(value);
        var result = new PeopleCustomFieldResponse { CustomFieldId = input.CustomFieldId, UserIds = ids };
        if (ids.Count == 0)
            return result;

        var path = "contacts/" + string.Join(",", ids.Select(Uri.EscapeDataString));
        var contacts = await Client.ExecuteWithErrorHandling<Envelope<ContactResponse>>(new RestRequest(path));
        var names = contacts.Data.ToDictionary(x => x.UserId, x => $"{x.FirstName} {x.LastName}".Trim());
        result.UserNames = ids.Select(id => names.GetValueOrDefault(id, string.Empty)).ToList();
        return result;
    }

    [Action("Update text custom field", Description = "Set the text in a custom field on a task.")]
    public Task UpdateTextCustomField([ActionParameter] UpdateTextCustomFieldRequest input)
    {
        var text = InputValidator.Required(input.Value, "Value");
        return Update(input.TaskId, input.CustomFieldId, FieldKind.Text, _ => text);
    }

    [Action("Update number custom field", Description = "Set a number, currency amount or percentage on a task.")]
    public Task UpdateNumberCustomField([ActionParameter] UpdateNumberCustomFieldRequest input)
    {
        if (!double.IsFinite(input.Value))
            throw new PluginMisconfigurationException("Enter a finite number in 'Value'.");

        return Update(input.TaskId, input.CustomFieldId, FieldKind.Number, _ => input.Value.ToString(CultureInfo.InvariantCulture));
    }

    [Action("Update date custom field", Description = "Set the date in a task's custom field, including a time if supplied.")]
    public Task UpdateDateCustomField([ActionParameter] UpdateDateCustomFieldRequest input)
        => Update(input.TaskId, input.CustomFieldId, FieldKind.Date, field => CustomFieldValues.FormatDate(input.Value, field.Settings?.AllowTime == true));

    [Action("Update checkbox custom field", Description = "Select or unselect a checkbox on a task.")]
    public Task UpdateCheckboxCustomField([ActionParameter] UpdateCheckboxCustomFieldRequest input)
        => Update(input.TaskId, input.CustomFieldId, FieldKind.Checkbox, _ => input.Value ? "true" : "false");

    [Action("Update single-select custom field", Description = "Select one option in a task's single-select field.")]
    public Task UpdateSingleSelectCustomField([ActionParameter] UpdateSingleSelectCustomFieldRequest input)
    {
        var value = InputValidator.Required(input.Value, "Value");
        return Update(input.TaskId, input.CustomFieldId, FieldKind.SingleSelect, field =>
        {
            CustomFieldValues.ValidateOptions(field, [value]);
            return value;
        });
    }

    [Action("Update multi-select custom field", Description = "Replace or add to the selected options in a task's multi-select field.")]
    public async Task UpdateMultiSelectCustomField([ActionParameter] UpdateMultiSelectCustomFieldRequest input)
    {
        var values = CustomFieldValues.RequiredList(input.Values, "Values");
        var field = await GetField(input.TaskId, input.CustomFieldId, FieldKind.MultiSelect, true);
        CustomFieldValues.ValidateOptions(field, values);
        if (input.AddOnUpdate == true)
        {
            var current = CustomFieldValues.Selections(await GetValue(input.TaskId, input.CustomFieldId));
            values = current.Union(values).ToList();
        }

        await Write(input.TaskId, input.CustomFieldId, JsonConvert.SerializeObject(values));
    }

    [Action("Update people custom field", Description = "Replace or add to the users selected in a task's people field.")]
    public async Task UpdatePeopleCustomField([ActionParameter] UpdatePeopleCustomFieldRequest input)
    {
        var ids = CustomFieldValues.RequiredList(input.UserIds, "User IDs").Select(x => x.Trim()).Distinct().ToList();
        if (ids.Any(id => id.Contains(',')))
            throw new PluginMisconfigurationException("Provide each user ID as a separate entry in 'User IDs'.");

        await GetField(input.TaskId, input.CustomFieldId, FieldKind.People, true);
        if (input.AddOnUpdate == true)
        {
            var current = CustomFieldValues.People(await GetValue(input.TaskId, input.CustomFieldId));
            ids = current.Union(ids).ToList();
        }

        await Write(input.TaskId, input.CustomFieldId, string.Join(",", ids));
    }

    [Action("Clear task custom field", Description = "Remove one custom field value from a task and keep the field definition.")]
    public Task ClearTaskCustomField([ActionParameter] ClearTaskCustomFieldRequest input)
        => Update(input.TaskId, input.CustomFieldId, FieldKind.Any, _ => null);

    private async Task<CustomFieldResponse> GetField(string taskId, string fieldId, FieldKind kind, bool writable)
    {
        InputValidator.Required(taskId, "Task ID");
        var request = new RestRequest($"customfields/{InputValidator.Id(fieldId, "Custom field ID")}");
        var response = await Client.ExecuteWithErrorHandling<Envelope<CustomFieldResponse>>(request);
        var field = response.Data.FirstOrDefault(x => x.CustomFieldId == fieldId);
        if (field == null || field.Archived)
            throw new PluginMisconfigurationException("Choose an active 'Custom field ID' that the connection can access.");

        if (!field.Matches(kind, false))
            throw new PluginMisconfigurationException($"'{field.Title}' has the wrong field type for this action. Choose a compatible 'Custom field ID' from the dropdown.");

        if (writable && !field.Matches(kind, true))
            throw new PluginMisconfigurationException($"'{field.Title}' is read-only. Choose a writable 'Custom field ID'.");

        return field;
    }

    private async Task<string?> Read(string taskId, string fieldId, FieldKind kind)
    {
        await GetField(taskId, fieldId, kind, false);
        return await GetValue(taskId, fieldId);
    }

    private async Task<string?> GetValue(string taskId, string fieldId)
    {
        var request = new RestRequest($"tasks/{InputValidator.Id(taskId, "Task ID")}");
        var response = await Client.ExecuteWithErrorHandling<Envelope<TaskResponse>>(request);
        var task = response.Data.FirstOrDefault(x => x.TaskId == taskId)
            ?? throw new PluginMisconfigurationException("Check 'Task ID' and the connection's access to this task.");
        var value = task.CustomFields.FirstOrDefault(x => x.CustomFieldId == fieldId)?.Value;
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private async Task Update(string taskId, string fieldId, FieldKind kind, Func<CustomFieldResponse, string?> getValue)
    {
        var field = await GetField(taskId, fieldId, kind, true);
        await Write(taskId, fieldId, getValue(field));
    }

    private async Task Write(string taskId, string fieldId, string? value)
    {
        var request = new RestRequest($"tasks/{InputValidator.Id(taskId, "Task ID")}", Method.Put)
            .Optional("customFields", new[] { new { id = fieldId, value } });
        await Client.ExecuteWithErrorHandling(request);
    }
}
