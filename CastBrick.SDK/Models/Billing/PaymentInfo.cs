namespace CastBrick.SDK.Models.Billing;

public class PaymentInfo
{
    public string Id { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string ProviderRef { get; set; } = default!;
    public int CreditsGranted { get; set; }
    public DateTime CreatedAt { get; set; }
}
