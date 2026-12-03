using Apps.Lara.Constants;
using Apps.Lara.Model;
using Apps.Lara.Model.Entities.Glossaries;
using Apps.Lara.Model.Identifiers;
using Apps.Lara.Model.Request.Glossaries;
using Apps.Lara.Model.Response.Glossaries;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Utils.Extensions.Files;
using RestSharp;

namespace Apps.Lara.Actions;

[ActionList("Glossaries")]
public class GlossaryActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : Invocable(invocationContext)
{
    [Action("Search glossaries", Description = "Searches all glossaries accessible to the account")]
    public async Task<SearchGlossariesResponse> SearchGlossaries()
    {
        var request = new RestRequest("glossaries");
        var response = await Client.ExecuteWithErrorHandling<ContentWrapper<List<GlossaryEntity>>>(request);
        return new(response.Content.Select(x => new GlossaryResponse(x)).ToArray());
    }

    [Action("Create glossary", Description = "Creates an empty glossary")]
    public async Task<GlossaryResponse> CreateGlossary([ActionParameter] CreateGlossaryRequest input)
    {
        var request = new RestRequest("glossaries", Method.Post)
            .AddJsonBody(new { name = input.Name.Trim() });

        var response = await Client.ExecuteWithErrorHandling<ContentWrapper<GlossaryEntity>>(request);
        return new(response.Content);
    }

    [Action("Add or update glossary entry", Description = "Adds or replaces a specific glossary entry")]
    public Task AddOrUpdateGlossaryEntry(
        [ActionParameter] GlossaryIdentifier glossaryIdentifier,
        [ActionParameter] AddOrUpdateGlossaryEntryRequest input)
    {
        input.Validate();

        var body = new Dictionary<string, object>
        {
            ["terms"] = input.Languages.Zip(input.Terms, (language, value) => new { language, value })
        };
        if (!string.IsNullOrWhiteSpace(input.EntryId))
            body["guid"] = input.EntryId;
        
        var request = new RestRequest($"/glossaries/{glossaryIdentifier.GlossaryId}/content", Method.Put).AddJsonBody(body);
        return Client.ExecuteWithErrorHandling(request);
    }

    [Action("Import glossary", Description = "Imports terms into a glossary from a CSV or TBX file")]
    public async Task ImportGlossary(
        [ActionParameter] GlossaryIdentifier glossaryIdentifier,
        [ActionParameter] ImportGlossaryRequest input)
    {
        var pollingDeadline = DateTime.UtcNow.AddMinutes(19); // Platform timeout is 20 mins
        
        await using var file = await fileManagementClient.DownloadAsync(input.File);
        var fileBytes = await file.GetByteData();

        string fileFormat;
        string inputFileExtension = Path.GetExtension(input.File.Name);

        if (string.IsNullOrWhiteSpace(input.FileFormat))
        {
            fileFormat = inputFileExtension.EndsWith("tbx", StringComparison.OrdinalIgnoreCase)
                ? GlossaryFileFormats.Tbx
                : GlossaryFileFormats.CsvUni;
        }
        else
            fileFormat = input.FileFormat;

        var importRequest = new RestRequest($"/glossaries/{glossaryIdentifier.GlossaryId}/import", Method.Post)
        {
            AlwaysMultipartFormData = true
        };
        importRequest.AddFile("csv", fileBytes, input.File.Name, "application/octet-stream");
        importRequest.AddParameter("content_type", fileFormat, ParameterType.GetOrPost);
        
        var importResponse = await Client.ExecuteWithErrorHandling<ContentWrapper<GlossaryImportStatusEntity>>(importRequest);

        string importTaskId = importResponse.Content.Id;
        double importProgress = importResponse.Content.Progress;
        
        while (importProgress < 1)
        {
            await Task.Delay(TimeSpan.FromSeconds(5));
            
            if (DateTime.UtcNow > pollingDeadline)
                throw new PluginApplicationException("Lara couldn't finish glossary import in 20 minutes");
            
            var progressRequest = new RestRequest($"glossaries/imports/{importTaskId}");
            var progressResponse = await Client.ExecuteWithErrorHandling<ContentWrapper<GlossaryImportStatusEntity>>(progressRequest);

            importProgress = progressResponse.Content.Progress;
        }
    }
}