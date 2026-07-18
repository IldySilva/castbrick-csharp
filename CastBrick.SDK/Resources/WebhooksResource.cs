using CastBrick.SDK.Models;
using CastBrick.SDK.Models.Webhooks;

namespace CastBrick.SDK.Resources;

/// <summary>Webhooks operations.</summary>
public sealed class WebhooksResource
{
    private readonly CastBrickHttpClient _client;

    internal WebhooksResource(CastBrickHttpClient client) => _client = client;

    /// <summary>List webhooks for the authenticated workspace.</summary>
    public Task<PagedResult<Webhook>> ListAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        return _client.GetAsync<PagedResult<Webhook>>($"webhooks?pageNumber={page}&pageSize={pageSize}", ct);
    }

    /// <summary>Get a webhook by ID.</summary>
    public Task<Webhook> GetAsync(string id, CancellationToken ct = default)
        => _client.GetAsync<Webhook>($"webhooks/{id}", ct);

    /// <summary>Create/register a new webhook.</summary>
    public Task<string> CreateAsync(CreateWebhookRequest request, CancellationToken ct = default)
        => _client.PostAsync<string>("webhooks", request, ct);

    /// <summary>Toggle the active status of a webhook.</summary>
    public Task ToggleAsync(string id, CancellationToken ct = default)
        => _client.PutAsync($"webhooks/{id}/toggle", new { }, ct);

    /// <summary>Send a sample event payload to verify endpoint connectivity.</summary>
    public Task TestAsync(string webhookId, string payload, CancellationToken ct = default)
        => _client.PostAsync("webhooks/test", new { webhookId, payload }, ct);

    /// <summary>List delivery attempt logs for a specific webhook.</summary>
    public Task<IEnumerable<WebhookLog>> ListLogsAsync(string id, int limit = 50, CancellationToken ct = default)
        => _client.GetAsync<IEnumerable<WebhookLog>>($"webhooks/{id}/logs?limit={limit}", ct);

    /// <summary>Retry delivery of a failed webhook event by log entry ID.</summary>
    public Task RetryAsync(string logId, CancellationToken ct = default)
        => _client.PostAsync($"webhooks/logs/{logId}/retry", null, ct);

    /// <summary>Delete a webhook configuration.</summary>
    public Task DeleteAsync(string id, CancellationToken ct = default)
        => _client.DeleteAsync($"webhooks/{id}", ct);
}
