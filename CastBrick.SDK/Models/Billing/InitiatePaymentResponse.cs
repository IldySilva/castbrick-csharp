namespace CastBrick.SDK.Models.Billing;

public class InitiatePaymentResponse
{
    public string PaymentUrl { get; set; } = default!;
    public string ProviderRef { get; set; } = default!;
    public string PaymentId { get; set; } = default!;
}
