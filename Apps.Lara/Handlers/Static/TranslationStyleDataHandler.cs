using Apps.Lara.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Lara.Handlers.Static;

public class TranslationStyleDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(TranslationStyles.Faithful, "Faithful"),
        new(TranslationStyles.Fluid, "Fluid"),
        new(TranslationStyles.Creative, "Creative")
    ];
}