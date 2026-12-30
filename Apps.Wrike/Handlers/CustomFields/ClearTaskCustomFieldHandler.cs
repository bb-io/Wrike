namespace Apps.Wrike.Handlers;

public class ClearTaskCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override bool Writable => true;
}
