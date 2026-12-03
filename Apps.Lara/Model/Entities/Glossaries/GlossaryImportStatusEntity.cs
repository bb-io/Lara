using Newtonsoft.Json;

namespace Apps.Lara.Model.Entities.Glossaries;

public class GlossaryImportStatusEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("progress")]
    public double Progress { get; set; }    // 0 to 1, where 1 = finished
}