namespace CastBrick.SDK.Models.Webhooks;

/// <summary>Known webhook event type names (values for <see cref="CreateWebhookRequest.EventType"/>).</summary>
public static class WebhookEventTypes
{
    /// <summary>SMS sent.</summary>
    public const string SmsSent = "SmsSent";
    /// <summary>SMS delivered.</summary>
    public const string SmsDelivered = "SmsDelivered";
    /// <summary>SMS failed.</summary>
    public const string SmsFailed = "SmsFailed";
    /// <summary>Contact created.</summary>
    public const string ContactCreated = "ContactCreated";
    /// <summary>Contact updated.</summary>
    public const string ContactUpdated = "ContactUpdated";
    /// <summary>Contact deleted.</summary>
    public const string ContactDeleted = "ContactDeleted";
    /// <summary>Campaign created.</summary>
    public const string CampaignCreated = "CampaignCreated";
    /// <summary>Campaign updated.</summary>
    public const string CampaignUpdated = "CampaignUpdated";
    /// <summary>Campaign deleted.</summary>
    public const string CampaignDeleted = "CampaignDeleted";
    /// <summary>Inbound message.</summary>
    public const string InboundMessage = "InboundMessage";
    /// <summary>Delivery receipt.</summary>
    public const string DeliveryReceipt = "DeliveryReceipt";
    /// <summary>Opt-out.</summary>
    public const string OptOut = "OptOut";
    /// <summary>Low balance.</summary>
    public const string LowBalance = "LowBalance";
    /// <summary>WhatsApp sent.</summary>
    public const string WhatsAppSent = "WhatsAppSent";
    /// <summary>WhatsApp delivered.</summary>
    public const string WhatsAppDelivered = "WhatsAppDelivered";
    /// <summary>WhatsApp failed.</summary>
    public const string WhatsAppFailed = "WhatsAppFailed";
    /// <summary>WhatsApp read.</summary>
    public const string WhatsAppRead = "WhatsAppRead";
    /// <summary>WhatsApp received.</summary>
    public const string WhatsAppReceived = "WhatsAppReceived";
    /// <summary>Partner accounts: a client reached its monthly limit or ran out of allocated balance.</summary>
    public const string PartnerClientLimitReached = "PartnerClientLimitReached";
    /// <summary>Live interactions: a session went live.</summary>
    public const string LiveSessionStarted = "LiveSessionStarted";
    /// <summary>Live interactions: a session ended (with a summary of its results).</summary>
    public const string LiveSessionEnded = "LiveSessionEnded";
    /// <summary>Live interactions: an activity closed (with its final results).</summary>
    public const string LiveActivityClosed = "LiveActivityClosed";
    /// <summary>Sender IDs: a sender ID request was approved.</summary>
    public const string SenderApproved = "SenderApproved";
    /// <summary>Sender IDs: a sender ID request was rejected (with the reason).</summary>
    public const string SenderRejected = "SenderRejected";
}
