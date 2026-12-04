using Apps.Lara.Handlers;
using Apps.Lara.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Lara.Model.Request.Translations;

public class TranslationSettingsRequest
{
    [Display("Glossary IDs"), DataSource(typeof(GlossaryDataHandler))]
    public IEnumerable<string>? GlossaryIds { get; set; }
    
    [Display("Translation style"), StaticDataSource(typeof(TranslationStyleDataHandler))]
    public string? Style { get; set; }

    [Display("Reasoning effort", Description = "Enables reasoning with the selected effort. Leave empty for standard translation")]
    [StaticDataSource(typeof(ReasoningEffortDataHandler))]
    public string? ReasoningEffort { get; set; }
}