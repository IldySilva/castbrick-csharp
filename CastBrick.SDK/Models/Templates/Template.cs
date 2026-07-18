namespace CastBrick.SDK.Models.Templates;

public class Template
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string? Subject { get; set; }
    public DateTime CreatedAt { get; set; }
}
