namespace CastBrick.SDK.Models.Live;

/// <summary>Aggregated results of a live session.</summary>
public sealed class LiveSessionResults
{
    /// <summary>Session ID.</summary>
    public Guid SessionId { get; set; }
    /// <summary><c>Draft</c>, <c>Live</c> or <c>Ended</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Activity currently shown on the presenter screen.</summary>
    public Guid? CurrentActivityId { get; set; }
    /// <summary>Number of participants.</summary>
    public int Participants { get; set; }
    /// <summary>Results per activity.</summary>
    public List<LiveActivityResults> Activities { get; set; } = [];
    /// <summary>Quiz leaderboard (null when the session has no quiz).</summary>
    public List<LiveLeaderboardEntry>? Leaderboard { get; set; }
}

/// <summary>Results of one activity.</summary>
public sealed class LiveActivityResults
{
    /// <summary>Activity ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Type (see <see cref="LiveActivityTypes"/>).</summary>
    public string Type { get; set; } = string.Empty;
    /// <summary>Question/title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary><c>Pending</c>, <c>Open</c> or <c>Closed</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Participants who answered.</summary>
    public int Participants { get; set; }
    /// <summary>Responses received.</summary>
    public int Responses { get; set; }
    /// <summary>Option counts and percentages (Poll, Vote, Quiz).</summary>
    public List<LiveOptionResult> Options { get; set; } = [];
    /// <summary>Visible words with counts (WordCloud).</summary>
    public List<LiveWordResult> Words { get; set; } = [];
    /// <summary>Text answers (QnA questions; WordCloud entries, including hidden ones).</summary>
    public List<LiveTextResult> Texts { get; set; } = [];
}

/// <summary>Count of one option.</summary>
public sealed class LiveOptionResult
{
    /// <summary>Option ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Key: A, B, C…</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>Label.</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>Votes.</summary>
    public int Count { get; set; }
    /// <summary>Percentage of votes (one decimal).</summary>
    public double Percent { get; set; }
    /// <summary>Quiz: the correct answer.</summary>
    public bool IsCorrect { get; set; }
}

/// <summary>A word of a word cloud.</summary>
public sealed class LiveWordResult
{
    /// <summary>Word.</summary>
    public string Text { get; set; } = string.Empty;
    /// <summary>Times it was sent.</summary>
    public int Count { get; set; }
}

/// <summary>A text answer (Q&amp;A question or word).</summary>
public sealed class LiveTextResult
{
    /// <summary>Response ID (use it to approve or reject).</summary>
    public Guid Id { get; set; }
    /// <summary>Text.</summary>
    public string Text { get; set; } = string.Empty;
    /// <summary><c>Accepted</c>, <c>PendingModeration</c>, <c>Approved</c> or <c>Rejected</c>.</summary>
    public string Status { get; set; } = string.Empty;
    /// <summary>Channel it came from (e.g. <c>Web</c>).</summary>
    public string Channel { get; set; } = string.Empty;
    /// <summary>When it was sent (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>A quiz leaderboard entry (most correct answers; ties go to the fastest).</summary>
public sealed class LiveLeaderboardEntry
{
    /// <summary>Rank (1 = first).</summary>
    public int Rank { get; set; }
    /// <summary>Name the participant typed (or "Participante XXXX").</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Correct answers.</summary>
    public int Correct { get; set; }
    /// <summary>Quiz questions answered.</summary>
    public int Answered { get; set; }
}
