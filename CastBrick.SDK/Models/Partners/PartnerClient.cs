namespace CastBrick.SDK.Models.Partners;

/// <summary>A partner client (end customer of a reseller account) with usage for the requested period.</summary>
public sealed class PartnerClient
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
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Monthly SMS limit (null = unlimited).</summary>
    public int? MonthlySmsLimit { get; set; }
    /// <summary>SMS counted against the limit in the current month.</summary>
    public int UsedThisMonth { get; set; }
    /// <summary>SMS sent in the period (not failed).</summary>
    public int Sent { get; set; }
    /// <summary>SMS delivered in the period.</summary>
    public int Delivered { get; set; }
    /// <summary>SMS failed in the period.</summary>
    public int Failed { get; set; }
    /// <summary>Cost (credits) in the period.</summary>
    public double Cost { get; set; }
    /// <summary>Number of API keys linked to the client.</summary>
    public int Keys { get; set; }
    /// <summary>Number of sender IDs linked to the client.</summary>
    public int Senders { get; set; }
    /// <summary>Last send (UTC).</summary>
    public DateTime? LastSentAt { get; set; }
    /// <summary>Verification codes sent in the period.</summary>
    public int VerificationsSent { get; set; }
    /// <summary>When the client was suspended (null = active).</summary>
    public DateTime? SuspendedAt { get; set; }
    /// <summary>Whether the client draws from an allocated SMS balance.</summary>
    public bool UsesAllocation { get; set; }
    /// <summary>Remaining allocated SMS balance.</summary>
    public int? AllocationBalance { get; set; }
    /// <summary>Resale price per SMS (Kz).</summary>
    public decimal? ResalePricePerSms { get; set; }
}

/// <summary>Aggregated totals of a partner clients report.</summary>
public sealed class PartnerClientsTotals
{
    /// <summary>Number of clients.</summary>
    public int Clients { get; set; }
    /// <summary>SMS sent.</summary>
    public int Sent { get; set; }
    /// <summary>SMS delivered.</summary>
    public int Delivered { get; set; }
    /// <summary>SMS failed.</summary>
    public int Failed { get; set; }
    /// <summary>Total cost (credits).</summary>
    public double Cost { get; set; }
    /// <summary>Clients that reached their limit.</summary>
    public int AtLimit { get; set; }
}

/// <summary>Partner clients report for a period.</summary>
public sealed class PartnerClientsReport
{
    /// <summary>Period start (UTC).</summary>
    public DateTime From { get; set; }
    /// <summary>Period end, exclusive (UTC).</summary>
    public DateTime To { get; set; }
    /// <summary>Totals.</summary>
    public PartnerClientsTotals Totals { get; set; } = new();
    /// <summary>Clients.</summary>
    public List<PartnerClient> Items { get; set; } = [];
}
