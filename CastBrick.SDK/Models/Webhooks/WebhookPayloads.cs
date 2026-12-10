namespace CastBrick.SDK.Models.Webhooks;

/// <summary>
/// Payload of SMS webhook events (SmsSent, SmsDelivered, SmsFailed, DeliveryReceipt).
/// Deserialize the request body with camelCase naming.
/// </summary>
public sealed class SmsWebhookPayload
{
    /// <summary>Message ID.</summary>
    public Guid MessageId { get; set; }
    /// <summary>Recipient phone.</summary>
    public string? To { get; set; }
    /// <summary>Sent date (UTC), on sent events.</summary>
    public DateTime? SentAt { get; set; }
    /// <summary>Delivery date (UTC), on delivered events.</summary>
    public DateTime? DeliveredAt { get; set; }
    /// <summary>Error, on failed events.</summary>
    public string? Error { get; set; }
    /// <summary>Provider status, on status updates.</summary>
    public string? Status { get; set; }
    /// <summary>Partner client the message belongs to. Absent (null) for non-partner messages.</summary>
    public Guid? PartnerClientId { get; set; }
}

/// <summary>Payload of the <c>PartnerClientLimitReached</c> webhook event.</summary>
public sealed class PartnerClientLimitReachedPayload
{
    /// <summary>Partner client ID.</summary>
    public Guid PartnerClientId { get; set; }
    /// <summary>Client name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary><c>monthly_limit</c> or <c>allocation_exhausted</c>.</summary>
    public string Reason { get; set; } = string.Empty;
    /// <summary>SMS used (null when the reason is <c>allocation_exhausted</c>).</summary>
    public int? Used { get; set; }
    /// <summary>Monthly limit (null when the reason is <c>allocation_exhausted</c>).</summary>
    public int? Limit { get; set; }
    /// <summary>Period (yyyy-MM).</summary>
    public string Period { get; set; } = string.Empty;
}

/// <summary>Payload of the <c>LiveSessionStarted</c> webhook event.</summary>
public sealed class LiveSessionStartedPayload
{
    /// <summary>Session ID.</summary>
    public Guid SessionId { get; set; }
    /// <summary>Session title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Public code (<c>https://castbrick.co/e/{code}</c>).</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>When the session went live (UTC).</summary>
    public DateTime? StartedAt { get; set; }
}

/// <summary>Payload of the <c>LiveActivityClosed</c> webhook event.</summary>
public sealed class LiveActivityClosedPayload
{
    /// <summary>Session ID.</summary>
    public Guid SessionId { get; set; }
    /// <summary>Session title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Public code.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Final results of the activity that closed.</summary>
    public CastBrick.SDK.Models.Live.LiveActivityResults? Activity { get; set; }
}

/// <summary>Payload of the <c>LiveSessionEnded</c> webhook event.</summary>
public sealed class LiveSessionEndedPayload
{
    /// <summary>Session ID.</summary>
    public Guid SessionId { get; set; }
    /// <summary>Session title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Public code.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>When the session went live (UTC).</summary>
    public DateTime? StartedAt { get; set; }
    /// <summary>When the session ended (UTC).</summary>
    public DateTime? EndedAt { get; set; }
    /// <summary>Results of every activity (and the quiz leaderboard).</summary>
    public CastBrick.SDK.Models.Live.LiveSessionResults? Results { get; set; }
}
