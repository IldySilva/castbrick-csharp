namespace CastBrick.SDK.Models.Partners;

/// <summary>Monthly statement of a partner client.</summary>
public sealed class PartnerClientStatement
{
    /// <summary>Partner name.</summary>
    public string PartnerName { get; set; } = string.Empty;
    /// <summary>Partner logo URL.</summary>
    public string? PartnerLogoUrl { get; set; }
    /// <summary>Client ID.</summary>
    public Guid ClientId { get; set; }
    /// <summary>Client name.</summary>
    public string ClientName { get; set; } = string.Empty;
    /// <summary>Contact person.</summary>
    public string? ContactName { get; set; }
    /// <summary>Contact e-mail.</summary>
    public string? ContactEmail { get; set; }
    /// <summary>Period (yyyy-MM).</summary>
    public string Period { get; set; } = string.Empty;
    /// <summary>SMS sent.</summary>
    public int Sent { get; set; }
    /// <summary>SMS delivered.</summary>
    public int Delivered { get; set; }
    /// <summary>SMS failed (not billed).</summary>
    public int Failed { get; set; }
    /// <summary>Verification codes sent.</summary>
    public int VerificationsSent { get; set; }
    /// <summary>Billable SMS (sent not failed + verification codes).</summary>
    public int Billable { get; set; }
    /// <summary>Resale price per SMS (Kz).</summary>
    public decimal? ResalePricePerSms { get; set; }
    /// <summary>Billable × resale price, when set.</summary>
    public decimal? ResaleAmountKz { get; set; }
    /// <summary>Daily breakdown.</summary>
    public List<PartnerStatementDay> Days { get; set; } = [];
    /// <summary>Per-sender breakdown.</summary>
    public List<PartnerStatementSender> Senders { get; set; } = [];
}

/// <summary>Statement daily row.</summary>
public sealed class PartnerStatementDay
{
    /// <summary>Date (yyyy-MM-dd).</summary>
    public string Date { get; set; } = string.Empty;
    /// <summary>SMS.</summary>
    public int Sms { get; set; }
    /// <summary>Verification codes sent.</summary>
    public int VerificationsSent { get; set; }
}

/// <summary>Statement per-sender row.</summary>
public sealed class PartnerStatementSender
{
    /// <summary>Sender ID.</summary>
    public string SenderId { get; set; } = string.Empty;
    /// <summary>SMS.</summary>
    public int Sms { get; set; }
}
