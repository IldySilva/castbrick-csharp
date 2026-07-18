namespace CastBrick.SDK.Models;

public class CursorPagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public string? NextCursor { get; set; }
}
