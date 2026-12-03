using Apps.Lara.Handlers;
using Apps.Lara.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.SDK.Blueprints.Interfaces.Translate;

namespace Apps.Lara.Model;

public class TranslateTextRequest : ITranslateTextInput
{
    [Display("Text")]
    public string Text { get; set; } = string.Empty;

    [Display("Source language")]
    [DataSource(typeof(LanguageDataHandler))]
    public string? SourceLanguage { get; set; }

    [Display("Target language")]
    [DataSource(typeof(LanguageDataHandler))]
    public string TargetLanguage { get; set; } = string.Empty;

    [Display("Instructions to customize")]
    public string? Instructions { get; set; }

    [Display("Priority")]
    [StaticDataSource(typeof(PriorityDataHandler))]
    public string? Priority { get; set; }

    [Display("Translation memory IDs")]
    [DataSource(typeof(MemoriesDataHandler))]
    public IEnumerable<string>? MemoryIds { get; set; }

    [Display("Glossary IDs")]
    [DataSource(typeof(GlossaryDataHandler))]
    public IEnumerable<string>? GlossaryIds { get; set; }
}