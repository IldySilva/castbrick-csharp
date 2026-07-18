namespace CastBrick.SDK.Models.Billing;

public class InitiatePaymentRequest
{
    public string PackageId { get; set; } = default!;
    public string Provider { get; set; } = default!;
    public string Method { get; set; } = default!;
    public string Currency { get; set; } = default!;
    public string ReturnUrl { get; set; } = default!;
    public string CancelUrl { get; set; } = default!;
    public string SuccessUrl { get; set; } = default!;
    public string FailureUrl { get; set; } = default!;
}
