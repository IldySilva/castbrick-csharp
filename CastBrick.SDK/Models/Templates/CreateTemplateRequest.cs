namespace CastBrick.SDK.Models.Templates;

public class CreateTemplateRequest
{
    public string Name { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string? Subject { get; set; }
}
