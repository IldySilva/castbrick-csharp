using System.Net;
using System.Text.Json;
using CastBrick.SDK.Models.Live;
using CastBrick.SDK.Models.Webhooks;

namespace CastBrick.SDK.Tests;

public class LiveTests
{
    private static readonly Guid SessionId = Guid.Parse("a1111111-1111-1111-1111-111111111111");
    private static readonly Guid ActivityId = Guid.Parse("a2222222-2222-2222-2222-222222222222");
    private static readonly Guid ResponseId = Guid.Parse("a3333333-3333-3333-3333-333333333333");

    private static (CastBrickClient, StubHandler) Create(string response = "{}", HttpStatusCode status = HttpStatusCode.OK)
    {
        var stub = new StubHandler { ResponseBody = response, Status = status };
        var cb = new CastBrickClient(new HttpClient(stub), new CastBrickOptions { ApiKey = "k", BaseUrl = "https://api.test/v1" });
        return (cb, stub);
    }

    [Fact]
    public async Task ListSessions_SendsPagingAndSearch()
    {
        var (cb, stub) = Create($$"""
            {"items":[{"id":"{{SessionId}}","title":"Town hall","keyword":null,"code":"K7M2QX","status":"Draft",
                       "channels":["Web"],"activities":2,"participants":0,"createdAt":"2026-12-01T10:00:00Z"}],
             "totalCount":1,"pageNumber":2,"totalPages":2,"hasNextPage":false,"hasPreviousPage":true}
            """);
        var page = await cb.Live.ListSessionsAsync(page: 2, pageSize: 10, search: "town hall");

        Assert.Equal(HttpMethod.Get, stub.Method);
        Assert.Equal("/v1/live/sessions", stub.Path);
        Assert.Contains("page=2", stub.Query);
        Assert.Contains("pageSize=10", stub.Query);
        Assert.Contains("search=town%20hall", stub.Query);
        Assert.Equal("K7M2QX", page.Items[0].Code);
        Assert.Equal(["Web"], page.Items[0].Channels);
    }

    [Fact]
    public async Task CreateSession_ReturnsId_AndOmitsNulls()
    {
        var (cb, stub) = Create($$"""{"id":"{{SessionId}}"}""");
        var id = await cb.Live.CreateSessionAsync(new SaveLiveSessionRequest { Title = "Town hall", ShowResultsToAudience = false });

        Assert.Equal(SessionId, id);
        Assert.Equal(HttpMethod.Post, stub.Method);
        Assert.Equal("/v1/live/sessions", stub.Path);
        Assert.Contains("\"title\":\"Town hall\"", stub.Body);
        Assert.Contains("\"showResultsToAudience\":false", stub.Body);
        Assert.DoesNotContain("keyword", stub.Body);
    }

    [Fact]
    public async Task GetSession_ParsesActivitiesAndPresenterToken()
    {
        var (cb, stub) = Create($$"""
            {"id":"{{SessionId}}","title":"Town hall","shortCode":"484","code":"K7M2QX","presenterToken":"a1b2c3",
             "status":"Live","channels":["Web"],"currentActivityId":"{{ActivityId}}","showResultsToAudience":true,
             "createdAt":"2026-12-01T10:00:00Z","participants":42,"responses":80,
             "activities":[{"id":"{{ActivityId}}","type":"Quiz","title":"Capital?","order":0,"status":"Open",
               "allowMultiple":false,"maxChoices":1,"allowChange":false,"channels":[],
               "options":[{"id":"{{Guid.NewGuid()}}","key":"A","label":"Luanda","order":0,"isCorrect":true}]}]}
            """);
        var s = await cb.Live.GetSessionAsync(SessionId);

        Assert.Equal($"/v1/live/sessions/{SessionId}", stub.Path);
        Assert.Equal("a1b2c3", s.PresenterToken);
        Assert.Equal(ActivityId, s.CurrentActivityId);
        Assert.Equal(LiveActivityTypes.Quiz, s.Activities[0].Type);
        Assert.True(s.Activities[0].Options[0].IsCorrect);
    }

    [Fact]
    public async Task SessionLifecycle_UsesExpectedRoutes()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);

        await cb.Live.UpdateSessionAsync(SessionId, new SaveLiveSessionRequest { Title = "Town hall 2" });
        Assert.Equal(HttpMethod.Put, stub.Method);
        Assert.Equal($"/v1/live/sessions/{SessionId}", stub.Path);

        await cb.Live.StartSessionAsync(SessionId);
        Assert.Equal($"/v1/live/sessions/{SessionId}/start", stub.Path);

        await cb.Live.EndSessionAsync(SessionId);
        Assert.Equal($"/v1/live/sessions/{SessionId}/end", stub.Path);

        await cb.Live.DeleteSessionAsync(SessionId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
    }

    [Fact]
    public async Task CreateAndUpdateActivity_SendBody_ReturnId()
    {
        var (cb, stub) = Create($$"""{"id":"{{ActivityId}}"}""");
        var id = await cb.Live.CreateActivityAsync(SessionId, new SaveLiveActivityRequest
        {
            Type = LiveActivityTypes.Quiz,
            Title = "Capital of Angola?",
            Options = [new() { Label = "Luanda", IsCorrect = true }, new() { Label = "Benguela" }],
        });
        Assert.Equal(ActivityId, id);
        Assert.Equal($"/v1/live/sessions/{SessionId}/activities", stub.Path);
        Assert.Contains("\"type\":\"Quiz\"", stub.Body);
        Assert.Contains("\"isCorrect\":true", stub.Body);

        var updated = await cb.Live.UpdateActivityAsync(SessionId, ActivityId,
            new SaveLiveActivityRequest { Type = LiveActivityTypes.WordCloud, Title = "One word" });
        Assert.Equal(ActivityId, updated);
        Assert.Equal(HttpMethod.Put, stub.Method);
        Assert.Equal($"/v1/live/sessions/{SessionId}/activities/{ActivityId}", stub.Path);
    }

    [Fact]
    public async Task ActivityOpenCloseDelete_UseExpectedRoutes()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);
        await cb.Live.OpenActivityAsync(ActivityId);
        Assert.Equal($"/v1/live/activities/{ActivityId}/open", stub.Path);
        await cb.Live.CloseActivityAsync(ActivityId);
        Assert.Equal($"/v1/live/activities/{ActivityId}/close", stub.Path);
        await cb.Live.DeleteActivityAsync(ActivityId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
        Assert.Equal($"/v1/live/activities/{ActivityId}", stub.Path);
    }

    [Fact]
    public async Task GetResults_ParsesOptionsWordsTextsAndLeaderboard()
    {
        var (cb, stub) = Create($$"""
            {"sessionId":"{{SessionId}}","status":"Live","currentActivityId":"{{ActivityId}}","participants":42,
             "activities":[
               {"id":"{{ActivityId}}","type":"Quiz","title":"Capital?","status":"Closed","participants":40,"responses":40,
                "options":[{"id":"{{Guid.NewGuid()}}","key":"A","label":"Luanda","count":30,"percent":75.0,"isCorrect":true}],
                "words":[],"texts":[]},
               {"id":"{{Guid.NewGuid()}}","type":"WordCloud","title":"One word","status":"Open","participants":3,"responses":3,
                "options":[],"words":[{"text":"Inovação","count":2}],
                "texts":[{"id":"{{ResponseId}}","text":"Inovação","status":"Accepted","channel":"Web","createdAt":"2026-12-01T10:07:00Z"}]}],
             "leaderboard":[{"rank":1,"name":"Ana","correct":1,"answered":1}]}
            """);
        var r = await cb.Live.GetResultsAsync(SessionId);

        Assert.Equal($"/v1/live/sessions/{SessionId}/results", stub.Path);
        Assert.Equal(75.0, r.Activities[0].Options[0].Percent);
        Assert.Equal("Inovação", r.Activities[1].Words[0].Text);
        Assert.Equal(ResponseId, r.Activities[1].Texts[0].Id);
        Assert.Equal("Ana", r.Leaderboard![0].Name);
    }

    [Fact]
    public async Task Moderation_UsesExpectedRoutes()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);
        await cb.Live.ApproveResponseAsync(ResponseId);
        Assert.Equal($"/v1/live/responses/{ResponseId}/approve", stub.Path);
        await cb.Live.RejectResponseAsync(ResponseId);
        Assert.Equal($"/v1/live/responses/{ResponseId}/reject", stub.Path);

        var (cb2, stub2) = Create("""{"updated":3}""");
        var n = await cb2.Live.SetWordHiddenAsync(ActivityId, "spam");
        Assert.Equal(3, n);
        Assert.Equal($"/v1/live/activities/{ActivityId}/words", stub2.Path);
        Assert.Contains("\"hide\":true", stub2.Body);
        await cb2.Live.SetWordHiddenAsync(ActivityId, "spam", hide: false);
        Assert.Contains("\"hide\":false", stub2.Body);
    }

    [Fact]
    public async Task SmsOnlyKey_ThrowsForbidden()
    {
        var (cb, _) = Create("""{"title":"Forbidden"}""", HttpStatusCode.Forbidden);
        var ex = await Assert.ThrowsAsync<CastBrickApiException>(() => cb.Live.ListSessionsAsync());
        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public void LiveWebhookPayloads_Deserialize()
    {
        var opts = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        var started = JsonSerializer.Deserialize<LiveSessionStartedPayload>(
            $$"""{"sessionId":"{{SessionId}}","title":"Town hall","code":"K7M2QX","startedAt":"2026-12-01T10:05:00Z"}""", opts)!;
        Assert.Equal("K7M2QX", started.Code);

        var closed = JsonSerializer.Deserialize<LiveActivityClosedPayload>(
            $$$"""{"sessionId":"{{{SessionId}}}","title":"T","code":"K7M2QX","activity":{"id":"{{{ActivityId}}}","type":"Poll","title":"Q","status":"Closed","participants":2,"responses":2,"options":[],"words":[],"texts":[]}}""", opts)!;
        Assert.Equal(ActivityId, closed.Activity!.Id);

        var ended = JsonSerializer.Deserialize<LiveSessionEndedPayload>(
            $$$"""{"sessionId":"{{{SessionId}}}","title":"T","code":"K7M2QX","startedAt":null,"endedAt":"2026-12-01T11:00:00Z","results":{"sessionId":"{{{SessionId}}}","status":"Ended","participants":2,"activities":[],"leaderboard":null}}""", opts)!;
        Assert.Equal("Ended", ended.Results!.Status);
        Assert.Null(ended.Results.Leaderboard);

        Assert.Equal("LiveSessionStarted", WebhookEventTypes.LiveSessionStarted);
        Assert.Equal("LiveSessionEnded", WebhookEventTypes.LiveSessionEnded);
        Assert.Equal("LiveActivityClosed", WebhookEventTypes.LiveActivityClosed);
    }
}
