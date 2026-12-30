using Apps.Wrike.Handlers;
using Apps.Wrike.Utils;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Tests.Wrike;

[TestClass]
public class CustomFieldValuesTests
{
    [DataTestMethod]
    [DataRow(19, 19)]
    [DataRow(20, 20)]
    [DataRow(21, 20)]
    public void OptionPickerLimitsDistinctMatchesToTwenty(int count, int expected)
    {
        var settings = new FieldSettingsResponse
        {
            Values = ["", "Value 1", "Value 1"],
            Options = Enumerable.Range(1, count).Select(i => new FieldOptionResponse { Value = $"Value {i}" }).ToList()
        };
        var options = FieldOptionHandler.GetOptions(settings, null).ToList();
        CollectionAssert.AreEqual(Enumerable.Range(1, expected).Select(i => $"Value {i}").ToList(), options.Select(x => x.Value).ToList());
    }

    [TestMethod]
    public void OptionSearchAndMappedValuesReachBeyondFirstTwenty()
    {
        var settings = new FieldSettingsResponse { Values = Enumerable.Range(1, 25).Select(i => $"Option {i}").ToList() };
        var item = FieldOptionHandler.GetOptions(settings, "option 25").Single();
        Assert.AreEqual("Option 25", item.DisplayName);
        var field = new CustomFieldResponse { Settings = settings };
        CustomFieldValues.ValidateOptions(field, [item.Value]);
        Assert.ThrowsException<PluginMisconfigurationException>(() => CustomFieldValues.ValidateOptions(field, ["Unknown"]));
        settings.AllowOtherValues = true;
        CustomFieldValues.ValidateOptions(field, ["Unknown"]);
    }

    [TestMethod]
    public void CalculatedFieldsAreReadableOnlyForTheMatchingType()
    {
        var number = new CustomFieldResponse { Type = "CalculatedNumeric" };
        var date = new CustomFieldResponse { Type = "CalculatedDate" };
        Assert.IsTrue(number.Matches(FieldKind.Number, false));
        Assert.IsTrue(date.Matches(FieldKind.Date, false));
        Assert.IsFalse(date.Matches(FieldKind.Number, false));
        Assert.IsFalse(number.Matches(FieldKind.Number, true));
        Assert.IsFalse(date.Matches(FieldKind.Date, true));
        Assert.IsFalse(number.Matches(FieldKind.Any, true));
        Assert.IsFalse(date.Matches(FieldKind.Any, true));
    }

    [DataTestMethod]
    [DataRow("Percentage")]
    [DataRow("Currency")]
    [DataRow("Numeric")]
    public void NumberPickerRespectsReadOnlyAndArchivedFields(string type)
    {
        var field = new CustomFieldResponse { Type = type, Settings = new() };
        Assert.IsTrue(field.Matches(FieldKind.Number, true));
        field.Settings.ReadOnly = true;
        Assert.IsTrue(field.Matches(FieldKind.Number, false));
        Assert.IsFalse(field.Matches(FieldKind.Number, true));
        Assert.IsFalse(field.Matches(FieldKind.Any, true));
        field.Archived = true;
        Assert.IsFalse(field.Matches(FieldKind.Number, false));
    }

    [TestMethod]
    public void SelectionsPreserveEmbeddedPunctuationAndDateLikeLabels()
    {
        var labels = new[] { "A, B", "Say \"Hello\"", "2027-03-01", "한국어" };
        CollectionAssert.AreEqual(labels, CustomFieldValues.Selections(JsonConvert.SerializeObject(labels)));
        CollectionAssert.AreEqual(new[] { "A", "B" }, CustomFieldValues.People("A, B"));
    }

    [TestMethod]
    public void InvalidValuesAreNotTreatedAsEmpty()
    {
        Assert.ThrowsException<PluginApplicationException>(() => CustomFieldValues.Selections("broken"));
        Assert.ThrowsException<PluginApplicationException>(() => CustomFieldValues.Selections("[null]"));
        Assert.ThrowsException<PluginApplicationException>(() => CustomFieldValues.Number("NaN"));
        Assert.ThrowsException<PluginApplicationException>(() => CustomFieldValues.Date("2026-02-29"));
        Assert.ThrowsException<PluginApplicationException>(() => CustomFieldValues.Checkbox("unknown"));
    }

    [TestMethod]
    public void EmptyUpdatesRequireExplicitClear()
    {
        Assert.ThrowsException<PluginMisconfigurationException>(() => CustomFieldValues.RequiredList([], "Values"));
        Assert.ThrowsException<PluginMisconfigurationException>(() => CustomFieldValues.RequiredList(["one", " "], "User IDs"));
    }
}
