using Apps.Lara.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Lara.Handlers.Static;

public class GlossaryFileFormatDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(GlossaryFileFormats.CsvUni, "CSV (unidirectional)"),
        new(GlossaryFileFormats.CsvMulti, "CSV (multidirectional)"),
        new(GlossaryFileFormats.Tbx, "TBX")
    ];
}