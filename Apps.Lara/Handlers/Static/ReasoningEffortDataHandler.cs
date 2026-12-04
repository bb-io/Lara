using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Lara.Handlers.Static;

public class ReasoningEffortDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("low", "Low"),
        new("medium", "Medium"),
        new("high", "High")
    ];
}