namespace CastBrick.SDK.Models.Live;

/// <summary>Request to create or update a live session.</summary>
public sealed class SaveLiveSessionRequest
{
    /// <summary>Title (required, max 200 characters).</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Reserved for SMS voting, which is not available yet. Leave null.</summary>
    public string? Keyword { get; set; }
    /// <summary>Participation channels. Currently only <c>Web</c> (the default). Null keeps the current value on update.</summary>
    public List<string>? Channels { get; set; }
    /// <summary>Show counts and percentages to participants (default true). Null keeps the current value on update.</summary>
    public bool? ShowResultsToAudience { get; set; }
}

/// <summary>Request to create or update an activity.</summary>
public sealed class SaveLiveActivityRequest
{
    /// <summary>Type: see <see cref="LiveActivityTypes"/>.</summary>
    public string Type { get; set; } = LiveActivityTypes.Poll;
    /// <summary>Question/title (required, max 300 characters).</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Options: Poll, Vote and Quiz need 2 to 20. A Quiz needs exactly one correct option.</summary>
    public List<LiveOptionInput>? Options { get; set; }
    /// <summary>Poll only: allow choosing several options.</summary>
    public bool AllowMultiple { get; set; }
    /// <summary>Poll with <see cref="AllowMultiple"/>: maximum options per participant.</summary>
    public int MaxChoices { get; set; } = 1;
    /// <summary>Poll only: allow participants to change their vote (default true).</summary>
    public bool? AllowChange { get; set; }
}

/// <summary>An option when creating or updating an activity.</summary>
public sealed class LiveOptionInput
{
    /// <summary>Label (max 200 characters).</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>Quiz only: marks the correct answer.</summary>
    public bool IsCorrect { get; set; }
}
