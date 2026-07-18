namespace CastBrick.SDK.Models.Webhooks;

public class WebhookLog
{
    public string Id { get; set; } = default!;
    public string WebhookId { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public int StatusCode { get; set; }
    public int Attempt { get; set; }
    public DateTime DeliveredAt { get; set; }
}
