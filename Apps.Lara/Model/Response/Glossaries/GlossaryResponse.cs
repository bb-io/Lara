using Apps.Lara.Model.Entities.Glossaries;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Lara.Model.Response.Glossaries;

public class GlossaryResponse(GlossaryEntity entity)
{
    [Display("Glossary ID")]
    public string Id { get; set; } = entity.Id;

    [Display("Glossary name")]
    public string Name { get; set; } = entity.Name;

    [Display("Glossary owner ID")]
    public string OwnerId { get; set; } = entity.OwnerId;

    [Display("Glossary created at")]
    public DateTime CreatedAt { get; set; } = entity.CreatedAt;

    [Display("Glossary updated at")]
    public DateTime UpdatedAt { get; set; } = entity.UpdatedAt;

    [Display("Glossary shared at")]
    public DateTime SharedAt { get; set; } = entity.SharedAt;
}