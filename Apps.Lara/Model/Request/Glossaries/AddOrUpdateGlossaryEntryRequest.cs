using Apps.Lara.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Lara.Model.Request.Glossaries;

public class AddOrUpdateGlossaryEntryRequest
{
    [Display("Languages", Description = "Language of each term, in the same order as 'Terms'. Put the source language first")] 
    [DataSource(typeof(LanguageDataHandler))]
    public IEnumerable<string> Languages { get; set; } = [];

    [Display("Terms", Description = "Term values, in the same order as 'Languages'")]
    public IEnumerable<string> Terms { get; set; } = [];

    [Display("Entry ID to update")]
    public string? EntryId { get; set; } = string.Empty;

    public void Validate()
    {
        if (Languages.Count() != Terms.Count())
            throw new PluginMisconfigurationException("'Languages' and 'Terms' inputs must have the same length");
    }
}