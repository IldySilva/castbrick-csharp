namespace CastBrick.SDK.Models.Senders;

/// <summary>Request a new sender ID. It starts as <c>Pending</c> until reviewed.</summary>
public sealed class CreateSenderRequest
{
    /// <summary>
    /// Sender ID (required): 1–11 characters (letters, digits, space, <c>.</c>, <c>-</c>, <c>&amp;</c>) with at least one letter,
    /// or a numeric sender of 3–15 digits.
    /// </summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>Description / justification (who uses it and why).</summary>
    public string? Description { get; set; }
    /// <summary>Partner accounts: link the sender to one of your clients.</summary>
    public Guid? PartnerClientId { get; set; }
}

/// <summary>Update a sender ID. Renaming it sends it back to <c>Pending</c>.</summary>
public sealed class UpdateSenderRequest
{
    /// <summary>Sender ID (required; same rules as <see cref="CreateSenderRequest.SenderId"/>).</summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>Description. Replaces the current one (null clears it).</summary>
    public string? Description { get; set; }
    /// <summary>Make this the account's default sender.</summary>
    public bool IsDefault { get; set; }
}
