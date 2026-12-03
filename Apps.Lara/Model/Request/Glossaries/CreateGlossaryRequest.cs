using Blackbird.Applications.Sdk.Common;

namespace Apps.Lara.Model.Request.Glossaries;

public class CreateGlossaryRequest
{
    [Display("Glossary name")]
    public string Name { get; set; } = string.Empty;
}