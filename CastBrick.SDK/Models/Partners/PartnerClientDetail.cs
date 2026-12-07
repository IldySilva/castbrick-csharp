namespace CastBrick.SDK.Models.Partners;

/// <summary>Full detail of a partner client.</summary>
public sealed class PartnerClientDetail
{
    /// <summary>Client ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Client name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Contact person.</summary>
    public string? ContactName { get; set; }
    /// <summary>Contact e-mail.</summary>
    public string? ContactEmail { get; set; }
    /// <summary>Contact phone.</summary>
    public string? ContactPhone { get; set; }
    /// <summary>Internal notes.</summary>
    public string? Notes { get; set; }
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Monthly SMS limit (null = unlimited).</summary>
    public int? MonthlySmsLimit { get; set; }
    /// <summary>SMS counted against the limit in the current month.</summary>
    public int UsedThisMonth { get; set; }
    /// <summary>Last send (UTC).</summary>
    public DateTime? LastSentAt { get; set; }
    /// <summary>Partner unit price per SMS (post-paid). Null for prepaid.</summary>
    public decimal? UnitPriceKz { get; set; }
    /// <summary>API keys linked to the client (masked).</summary>
    public List<PartnerClientKey> Keys { get; set; } = [];
    /// <summary>Sender IDs linked to the client.</summary>
    public List<PartnerClientSender> Senders { get; set; } = [];
    /// <summary>Monthly usage.</summary>
    public List<PartnerClientMonth> Months { get; set; } = [];
    /// <summary>When the client was suspended (null = active).</summary>
    public DateTime? SuspendedAt { get; set; }
    /// <summary>Suspension reason.</summary>
    public string? SuspendedReason { get; set; }
    /// <summary>Resale price per SMS (Kz).</summary>
    public decimal? ResalePricePerSms { get; set; }
    /// <summary>Whether the client draws from an allocated SMS balance.</summary>
    public bool UsesAllocation { get; set; }
    /// <summary>Total SMS ever allocated.</summary>
    public int? AllocatedTotal { get; set; }
    /// <summary>Remaining allocated SMS balance.</summary>
    public int? AllocationBalance { get; set; }
    /// <summary>Allocation history.</summary>
    public List<PartnerClientAllocation>? Allocations { get; set; }
    /// <summary>Whether the contact is e-mailed when limits are reached.</summary>
    public bool NotifyContact { get; set; }
    /// <summary>Read-only portal token (null = portal disabled).</summary>
    public string? PortalToken { get; set; }
}

/// <summary>An API key linked to a partner client (key is masked).</summary>
public sealed class PartnerClientKey
{
    /// <summary>Key ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Key name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Masked key.</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>Permission.</summary>
    public string Permission { get; set; } = string.Empty;
    /// <summary>Whether the key is active.</summary>
    public bool IsActive { get; set; }
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Last use (UTC).</summary>
    public DateTime? LastUsedAt { get; set; }
}

/// <summary>A sender ID linked to a partner client.</summary>
public sealed class PartnerClientSender
{
    /// <summary>Sender record ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Sender ID text.</summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>Approval status.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Whether it is the client's default sender.</summary>
    public bool IsDefault { get; set; }
}

/// <summary>Monthly usage of a partner client.</summary>
public sealed class PartnerClientMonth
{
    /// <summary>Period (yyyy-MM).</summary>
    public string Period { get; set; } = string.Empty;
    /// <summary>SMS sent.</summary>
    public int Sent { get; set; }
    /// <summary>SMS delivered.</summary>
    public int Delivered { get; set; }
    /// <summary>SMS failed.</summary>
    public int Failed { get; set; }
    /// <summary>Cost (credits).</summary>
    public double Cost { get; set; }
    /// <summary>Cost to the partner (Kz, post-paid only).</summary>
    public decimal? AmountKz { get; set; }
    /// <summary>Verification codes sent.</summary>
    public int VerificationsSent { get; set; }
    /// <summary>Amount to bill the client (Kz), when a resale price is set.</summary>
    public decimal? ResaleAmountKz { get; set; }
    /// <summary>ResaleAmountKz minus AmountKz, when both exist.</summary>
    public decimal? MarginKz { get; set; }
}

/// <summary>An SMS allocation movement.</summary>
public sealed class PartnerClientAllocation
{
    /// <summary>Allocation ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Amount (negative = removed).</summary>
    public int Amount { get; set; }
    /// <summary>Note.</summary>
    public string? Note { get; set; }
    /// <summary>Date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}
