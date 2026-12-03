using Apps.Lara.Model;
using Apps.Lara.Model.Entities.Glossaries;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Lara.Handlers;

public class GlossaryDataHandler(InvocationContext context) : Invocable(context), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken cancellationToken)
    {
        var request = new RestRequest("glossaries");
        var response = await Client.ExecuteWithErrorHandling<ContentWrapper<List<GlossaryEntity>>>(request);
        return response.Content.Select(x => new DataSourceItem(x.Id, x.Name)).ToList();
    }
}