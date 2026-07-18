namespace CastBrick.SDK.Models.Webhooks;

public class CreateWebhookRequest
{
    public string Endpoint { get; set; } = default!;
    public string EventType { get; set; } = default!;
}
