namespace CastBrick.SDK.Models.Segments;

public class CreateSegmentRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? RulesOperator { get; set; }
    public string? Rules { get; set; }
}
