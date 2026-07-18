namespace CastBrick.SDK.Models.Webhooks;

public class Webhook
{
    public string Id { get; set; } = default!;
    public string Endpoint { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
