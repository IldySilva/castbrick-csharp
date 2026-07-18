namespace CastBrick.SDK.Models.Billing;

public class BillingBalance
{
    public int Balance { get; set; }
    public int LowBalanceThreshold { get; set; }
    public string AlertEmail { get; set; } = default!;
    public DateTime? LastAlertSentAt { get; set; }
}
