using CastBrick.SDK.Models;
using CastBrick.SDK.Models.Live;

namespace CastBrick.SDK.Resources;

/// <summary>
/// Live interactions: polls, votes, word clouds, audience Q&amp;A and quizzes.
/// Participants answer on the web at <c>https://castbrick.co/e/{code}</c>; the presenter screen is
/// <c>https://castbrick.co/present/{presenterToken}</c>. Requires an API key with full permission (SMS-only keys get 403).
/// </summary>
public sealed class LiveResource
{
    private readonly CastBrickHttpClient _client;

    internal LiveResource(CastBrickHttpClient client) => _client = client;

    // ── Sessions ──────────────────────────────────────────────────────────────

    /// <summary>List sessions, most recent first.</summary>
    public Task<PagedResult<LiveSessionListItem>> ListSessionsAsync(
        int page = 1,
        int pageSize = 20,
        string? search = null,
        CancellationToken ct = default)
    {
        var url = $"live/sessions?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
        return _client.GetAsync<PagedResult<LiveSessionListItem>>(url, ct);
    }

    /// <summary>Create a session (status <c>Draft</c>). Returns the new session ID.</summary>
    public async Task<Guid> CreateSessionAsync(SaveLiveSessionRequest request, CancellationToken ct = default)
        => (await _client.PostAsync<IdResponse>("live/sessions", request, ct)).Id;

    /// <summary>Get a session with its activities, public code and presenter token.</summary>
    public Task<LiveSession> GetSessionAsync(Guid sessionId, CancellationToken ct = default)
        => _client.GetAsync<LiveSession>($"live/sessions/{sessionId}", ct);

    /// <summary>Update a session. Ended sessions cannot be changed.</summary>
    public Task UpdateSessionAsync(Guid sessionId, SaveLiveSessionRequest request, CancellationToken ct = default)
        => _client.PutAsync($"live/sessions/{sessionId}", request, ct);

    /// <summary>Delete a session with all its activities and responses.</summary>
    public Task DeleteSessionAsync(Guid sessionId, CancellationToken ct = default)
        => _client.DeleteAsync($"live/sessions/{sessionId}", ct);

    /// <summary>Put the session live (sends the <c>LiveSessionStarted</c> webhook the first time).</summary>
    public Task StartSessionAsync(Guid sessionId, CancellationToken ct = default)
        => _client.PostAsync($"live/sessions/{sessionId}/start", null, ct);

    /// <summary>End the session: closes the open activity and sends <c>LiveSessionEnded</c>. Cannot be undone.</summary>
    public Task EndSessionAsync(Guid sessionId, CancellationToken ct = default)
        => _client.PostAsync($"live/sessions/{sessionId}/end", null, ct);

    /// <summary>Aggregated results of every activity (and the quiz leaderboard, when there are quizzes).</summary>
    public Task<LiveSessionResults> GetResultsAsync(Guid sessionId, CancellationToken ct = default)
        => _client.GetAsync<LiveSessionResults>($"live/sessions/{sessionId}/results", ct);

    // ── Activities ────────────────────────────────────────────────────────────

    /// <summary>Add an activity to a session. Returns the new activity ID.</summary>
    public async Task<Guid> CreateActivityAsync(Guid sessionId, SaveLiveActivityRequest request, CancellationToken ct = default)
        => (await _client.PostAsync<IdResponse>($"live/sessions/{sessionId}/activities", request, ct)).Id;

    /// <summary>Update an activity. Type and options cannot change once it has responses. Returns the activity ID.</summary>
    public async Task<Guid> UpdateActivityAsync(Guid sessionId, Guid activityId, SaveLiveActivityRequest request, CancellationToken ct = default)
        => (await _client.PutAsync<IdResponse>($"live/sessions/{sessionId}/activities/{activityId}", request, ct)).Id;

    /// <summary>Delete an activity and its responses.</summary>
    public Task DeleteActivityAsync(Guid activityId, CancellationToken ct = default)
        => _client.DeleteAsync($"live/activities/{activityId}", ct);

    /// <summary>Open an activity for answers. Closes the one that was open and puts the session live.</summary>
    public Task OpenActivityAsync(Guid activityId, CancellationToken ct = default)
        => _client.PostAsync($"live/activities/{activityId}/open", null, ct);

    /// <summary>Close an activity (sends <c>LiveActivityClosed</c> with its final results).</summary>
    public Task CloseActivityAsync(Guid activityId, CancellationToken ct = default)
        => _client.PostAsync($"live/activities/{activityId}/close", null, ct);

    // ── Moderation ────────────────────────────────────────────────────────────

    /// <summary>Approve an audience question (or word) so it shows on the presenter screen.</summary>
    public Task ApproveResponseAsync(Guid responseId, CancellationToken ct = default)
        => _client.PostAsync($"live/responses/{responseId}/approve", null, ct);

    /// <summary>Reject an audience question (or word).</summary>
    public Task RejectResponseAsync(Guid responseId, CancellationToken ct = default)
        => _client.PostAsync($"live/responses/{responseId}/reject", null, ct);

    /// <summary>Hide (or show again with <paramref name="hide"/> = false) a word in a word cloud. Returns how many responses were updated.</summary>
    public async Task<int> SetWordHiddenAsync(Guid activityId, string text, bool hide = true, CancellationToken ct = default)
        => (await _client.PostAsync<UpdatedResponse>($"live/activities/{activityId}/words",
            new WordBody { Text = text, Hide = hide }, ct)).Updated;

    private sealed class IdResponse { public Guid Id { get; set; } }
    private sealed class UpdatedResponse { public int Updated { get; set; } }
    private sealed class WordBody { public string Text { get; set; } = string.Empty; public bool Hide { get; set; } }
}
