namespace Apps.Lara.Extensions;

public static class TranslationBodyExtensions
{
    public static void AddTranslationMemories(this Dictionary<string, object> body, IEnumerable<string>? memoryIds)
    {
        body.AddDistinctIds("adapt_to", memoryIds);
    }

    public static void AddGlossaries(this Dictionary<string, object> body, IEnumerable<string>? glossaryIds)
    {
        body.AddDistinctIds("glossaries", glossaryIds);
    }

    private static void AddDistinctIds(this Dictionary<string, object> body, string key, IEnumerable<string>? ids)
    {
        var distinctIds = ids?
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct()
            .ToArray() ?? [];

        if (distinctIds.Length > 0)
            body[key] = distinctIds;
    }
}
