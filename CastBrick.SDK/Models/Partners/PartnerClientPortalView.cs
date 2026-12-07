namespace CastBrick.SDK.Models.Partners;

/// <summary>Public, read-only view of a client portal (no prices or keys).</summary>
public sealed class PartnerClientPortalView
{
    /// <summary>Partner name.</summary>
    public string PartnerName { get; set; } = string.Empty;
    /// <summary>Partner logo URL.</summary>
    public string? PartnerLogoUrl { get; set; }
    /// <summary>Client name.</summary>
    public string ClientName { get; set; } = string.Empty;
    /// <summary>Whether the client is suspended.</summary>
    public bool Suspended { get; set; }
    /// <summary>Monthly SMS limit.</summary>
    public int? MonthlySmsLimit { get; set; }
    /// <summary>SMS used this month.</summary>
    public int UsedThisMonth { get; set; }
    /// <summary>Whether the client draws from an allocated balance.</summary>
    public bool UsesAllocation { get; set; }
    /// <summary>Remaining allocated balance.</summary>
    public int? AllocationBalance { get; set; }
    /// <summary>Last months of usage.</summary>
    public List<PartnerClientPortalMonth> Months { get; set; } = [];
    /// <summary>Sender IDs.</summary>
    public List<PartnerClientPortalSender> Senders { get; set; } = [];
}

/// <summary>Portal monthly usage.</summary>
public sealed class PartnerClientPortalMonth
{
    /// <summary>Period (yyyy-MM).</summary>
    public string Period { get; set; } = string.Empty;
    /// <summary>SMS sent.</summary>
    public int Sent { get; set; }
    /// <summary>SMS delivered.</summary>
    public int Delivered { get; set; }
    /// <summary>SMS failed.</summary>
    public int Failed { get; set; }
    /// <summary>Verification codes sent.</summary>
    public int VerificationsSent { get; set; }
}

/// <summary>Portal sender.</summary>
public sealed class PartnerClientPortalSender
{
    /// <summary>Sender ID.</summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>Status.</summary>
    public string Status { get; set; } = string.Empty;
}
