namespace CastBrick.SDK.Models.Senders;

/// <summary>Known sender ID status values (<see cref="Sender.Status"/>).</summary>
public static class SenderStatuses
{
    /// <summary>Waiting for review (new request, or renamed).</summary>
    public const string Pending = "Pending";
    /// <summary>Approved: can be used to send SMS.</summary>
    public const string Approved = "Approved";
    /// <summary>Rejected: see <see cref="Sender.RejectionReason"/>.</summary>
    public const string Rejected = "Rejected";
}

/// <summary>An SMS sender ID (alphanumeric or numeric "from" name) and its approval state.</summary>
public sealed class Sender
{
    /// <summary>Sender record ID.</summary>
    public Guid Id { get; set; }
    /// <summary>The sender ID text shown to recipients (e.g. <c>ACME</c>).</summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>Description / justification of the request.</summary>
    public string? Description { get; set; }
    /// <summary><c>Pending</c>, <c>Approved</c> or <c>Rejected</c> (see <see cref="SenderStatuses"/>).</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Whether this is the account's default sender.</summary>
    public bool IsDefault { get; set; }
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Partner client the sender is linked to (partner accounts only).</summary>
    public Guid? PartnerClientId { get; set; }
    /// <summary>Name of the linked partner client.</summary>
    public string? PartnerClientName { get; set; }
    /// <summary>Reason given when the request was rejected.</summary>
    public string? RejectionReason { get; set; }
    /// <summary>When the request was last reviewed (UTC).</summary>
    public DateTime? ReviewedAt { get; set; }
}

/// <summary>A supporting document attached to a sender ID request.</summary>
public sealed class SenderDocument
{
    /// <summary>Document ID.</summary>
    public Guid Id { get; set; }
    /// <summary>File name.</summary>
    public string FileName { get; set; } = string.Empty;
    /// <summary>MIME type (<c>application/pdf</c>, <c>image/png</c> or <c>image/jpeg</c>).</summary>
    public string ContentType { get; set; } = string.Empty;
    /// <summary>Size in bytes.</summary>
    public long Size { get; set; }
    /// <summary>Upload date (UTC).</summary>
    public DateTime UploadedAt { get; set; }
}
