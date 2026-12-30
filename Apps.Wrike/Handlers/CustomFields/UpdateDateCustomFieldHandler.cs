namespace Apps.Wrike.Handlers;

public class UpdateDateCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.Date;
    private protected override bool Writable => true;
}
