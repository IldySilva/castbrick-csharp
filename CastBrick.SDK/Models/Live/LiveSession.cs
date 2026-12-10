namespace CastBrick.SDK.Models.Live;

/// <summary>Known live activity types (values for <see cref="SaveLiveActivityRequest.Type"/>).</summary>
public static class LiveActivityTypes
{
    /// <summary>Poll with options (single or multiple choice).</summary>
    public const string Poll = "Poll";
    /// <summary>Vote: one choice per participant.</summary>
    public const string Vote = "Vote";
    /// <summary>Word cloud: short free-text answers.</summary>
    public const string WordCloud = "WordCloud";
    /// <summary>Audience questions (Q&amp;A), with moderation.</summary>
    public const string QnA = "QnA";
    /// <summary>Quiz: options with exactly one correct answer, with a leaderboard.</summary>
    public const string Quiz = "Quiz";
}

/// <summary>A live session as returned in the sessions list.</summary>
public sealed class LiveSessionListItem
{
    /// <summary>Session ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Reserved for SMS voting (not available yet).</summary>
    public string? Keyword { get; set; }
    /// <summary>Public code: participants join at <c>https://castbrick.co/e/{code}</c>.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary><c>Draft</c>, <c>Live</c> or <c>Ended</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Participation channels (e.g. <c>Web</c>).</summary>
    public List<string> Channels { get; set; } = [];
    /// <summary>Number of activities.</summary>
    public int Activities { get; set; }
    /// <summary>Number of participants.</summary>
    public int Participants { get; set; }
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>When the session went live (UTC).</summary>
    public DateTime? StartedAt { get; set; }
    /// <summary>When the session ended (UTC).</summary>
    public DateTime? EndedAt { get; set; }
}

/// <summary>A live session with its activities.</summary>
public sealed class LiveSession
{
    /// <summary>Session ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Reserved for SMS voting (not available yet).</summary>
    public string? Keyword { get; set; }
    /// <summary>Short code (reserved for SMS voting).</summary>
    public string ShortCode { get; set; } = string.Empty;
    /// <summary>Public code: participants join at <c>https://castbrick.co/e/{code}</c>.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Token of the presenter screen <c>https://castbrick.co/present/{presenterToken}</c>. Treat it like a secret.</summary>
    public string PresenterToken { get; set; } = string.Empty;
    /// <summary><c>Draft</c>, <c>Live</c> or <c>Ended</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Participation channels (e.g. <c>Web</c>).</summary>
    public List<string> Channels { get; set; } = [];
    /// <summary>Activity currently shown on the presenter screen.</summary>
    public Guid? CurrentActivityId { get; set; }
    /// <summary>Whether participants see counts and percentages.</summary>
    public bool ShowResultsToAudience { get; set; }
    /// <summary>Creation date (UTC).</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>When the session went live (UTC).</summary>
    public DateTime? StartedAt { get; set; }
    /// <summary>When the session ended (UTC).</summary>
    public DateTime? EndedAt { get; set; }
    /// <summary>Number of participants.</summary>
    public int Participants { get; set; }
    /// <summary>Number of responses.</summary>
    public int Responses { get; set; }
    /// <summary>Activities, in order.</summary>
    public List<LiveActivity> Activities { get; set; } = [];
}

/// <summary>An activity (poll, vote, word cloud, Q&amp;A or quiz).</summary>
public sealed class LiveActivity
{
    /// <summary>Activity ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Type (see <see cref="LiveActivityTypes"/>).</summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>Question/title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Position in the session.</summary>
    public int Order { get; set; }
    /// <summary><c>Pending</c>, <c>Open</c> or <c>Closed</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Poll: several options may be chosen.</summary>
    public bool AllowMultiple { get; set; }
    /// <summary>Maximum options per participant.</summary>
    public int MaxChoices { get; set; }
    /// <summary>Poll: participants may change their vote.</summary>
    public bool AllowChange { get; set; }
    /// <summary>Channel restriction (empty = all session channels).</summary>
    public List<string> Channels { get; set; } = [];
    /// <summary>When it was opened (UTC).</summary>
    public DateTime? OpenedAt { get; set; }
    /// <summary>When it was closed (UTC).</summary>
    public DateTime? ClosedAt { get; set; }
    /// <summary>Options (Poll, Vote, Quiz).</summary>
    public List<LiveOption> Options { get; set; } = [];
}

/// <summary>An activity option.</summary>
public sealed class LiveOption
{
    /// <summary>Option ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Key: A, B, C…</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>Label.</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>Position.</summary>
    public int Order { get; set; }
    /// <summary>Quiz: the correct answer.</summary>
    public bool IsCorrect { get; set; }
}
