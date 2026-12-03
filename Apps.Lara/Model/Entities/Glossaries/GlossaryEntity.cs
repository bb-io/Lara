using Newtonsoft.Json;

namespace Apps.Lara.Model.Entities.Glossaries;

public class GlossaryEntity
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("owner_id")]
    public string OwnerId { get; set; } = string.Empty;

    [JsonProperty("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [JsonProperty("updated_at")] 
    public DateTime UpdatedAt { get; set; }
    
    [JsonProperty("shared_at")]
    public DateTime SharedAt { get; set; }
}