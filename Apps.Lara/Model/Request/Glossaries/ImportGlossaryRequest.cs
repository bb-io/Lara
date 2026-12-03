using Apps.Lara.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Lara.Model.Request.Glossaries;

public class ImportGlossaryRequest
{
    [Display("File", Description = "CSV or TBX file")]
    public FileReference File { get; set; } = null!;

    [Display("File format", Description = "Defaults to TBX for .tbx files, otherwise CSV (unidirectional)")]
    [StaticDataSource(typeof(GlossaryFileFormatDataHandler))]
    public string? FileFormat { get; set; }
}