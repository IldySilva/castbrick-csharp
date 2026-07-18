namespace CastBrick.SDK.Models.Segments;

public class Segment
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? RulesOperator { get; set; }
    public int ContactCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
