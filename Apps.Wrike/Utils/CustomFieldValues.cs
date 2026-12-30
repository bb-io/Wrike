using System.Globalization;

namespace Apps.Wrike.Utils;

internal static class CustomFieldValues
{
    public static double? Number(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number))
            return number;

        throw InvalidValue("number");
    }

    public static bool? Checkbox(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        return bool.TryParse(value, out var result) ? result : throw InvalidValue("checkbox");
    }

    public static DateTime? Date(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        if (DateTime.TryParseExact(value, ["yyyy-MM-dd", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK", "yyyy-MM-dd'T'HH:mm:ssK"],
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var result))
            return result;

        throw InvalidValue("date");
    }

    public static string FormatDate(DateTime value, bool allowTime)
    {
        if (!allowTime && value.TimeOfDay == TimeSpan.Zero)
            return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var utc = value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value;
        return utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
    }

    public static List<string> Selections(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return [];

        try
        {
            var values = System.Text.Json.JsonSerializer.Deserialize<List<string>>(value);
            if (values is null || values.Any(string.IsNullOrWhiteSpace))
                throw InvalidValue("multi-select");

            return values;
        }
        catch (System.Text.Json.JsonException)
        {
            throw InvalidValue("multi-select");
        }
    }

    public static List<string> People(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return [];

        return value.TrimStart().StartsWith('[')
            ? Selections(value)
            : value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    public static List<string> RequiredList(List<string>? items, string label)
    {
        if (items == null || items.Count == 0 || items.Any(string.IsNullOrWhiteSpace))
            throw new PluginMisconfigurationException($"Provide at least one non-empty entry in '{label}'. To remove every value, use Clear task custom field.");

        return items.Distinct(StringComparer.Ordinal).ToList();
    }

    public static void ValidateOptions(CustomFieldResponse field, IEnumerable<string> values)
    {
        if (field.Settings is not { AllowOtherValues: false } settings)
            return;

        var choices = settings.Choices().ToHashSet(StringComparer.Ordinal);
        if (values.Any(value => !choices.Contains(value)))
            throw new PluginMisconfigurationException($"Select a configured option for '{field.Title}' or map its exact name.");
    }

    private static PluginApplicationException InvalidValue(string kind) =>
        new($"Wrike returned an unreadable {kind} value. Check the selected custom field on the task.");
}
