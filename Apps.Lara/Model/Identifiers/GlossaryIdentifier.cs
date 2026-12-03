using Apps.Lara.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Lara.Model.Identifiers;

public class GlossaryIdentifier
{
    [Display("Glossary ID"), DataSource(typeof(GlossaryDataHandler))]
    public string GlossaryId { get; set; } = string.Empty;
}