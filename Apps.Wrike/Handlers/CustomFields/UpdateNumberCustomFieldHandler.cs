namespace Apps.Wrike.Handlers;

public class UpdateNumberCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Number;
    private protected override bool Writable => true;
}
