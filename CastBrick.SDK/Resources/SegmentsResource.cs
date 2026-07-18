using CastBrick.SDK.Models;
using CastBrick.SDK.Models.Segments;

namespace CastBrick.SDK.Resources;

/// <summary>Segments operations.</summary>
public sealed class SegmentsResource
{
    private readonly CastBrickHttpClient _client;

    internal SegmentsResource(CastBrickHttpClient client) => _client = client;

    /// <summary>List segments for the authenticated workspace.</summary>
    public Task<PagedResult<Segment>> ListAsync(
        int page = 1,
        int pageSize = 50,
        string? search = null,
        CancellationToken ct = default)
    {
        var url = $"audience/segments?pageNumber={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
        return _client.GetAsync<PagedResult<Segment>>(url, ct);
    }

    /// <summary>Create a new dynamic segment.</summary>
    public Task<string> CreateAsync(CreateSegmentRequest request, CancellationToken ct = default)
        => _client.PostAsync<string>("audience/segments", request, ct);

    /// <summary>Update an existing segment.</summary>
    public Task UpdateAsync(string id, UpdateSegmentRequest request, CancellationToken ct = default)
        => _client.PutAsync($"audience/segments/{id}", request, ct);

    /// <summary>Delete a segment.</summary>
    public Task DeleteAsync(string id, CancellationToken ct = default)
        => _client.DeleteAsync($"audience/segments/{id}", ct);
}
