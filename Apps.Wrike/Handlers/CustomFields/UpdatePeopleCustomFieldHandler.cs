namespace Apps.Wrike.Handlers;

public class UpdatePeopleCustomFieldHandler(InvocationContext context, [ActionParameter] SpaceIdentifier parent)
    : CustomFieldHandler(context, parent)
{
    private protected override FieldKind Kind => FieldKind.People;
    private protected override bool Writable => true;
}
