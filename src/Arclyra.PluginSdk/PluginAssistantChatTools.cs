namespace Arclyra.PluginSdk;

/// <summary>Opaque workspace-local navigation hints; never contains a manuscript or file path.</summary>
public sealed record PluginAssistantChatLocation(string? StoryId, string? StoryTitle, string? ChapterId, int? ChapterNumber,
    bool HasSelectedText, bool CanProposeChanges)
{
    public IReadOnlyList<PluginAssistantChatProposalHint> PendingProposals { get; init; } = [];
}
public sealed record PluginAssistantChatProposalHint(string StoryId, string StoryTitle, string Summary);

/// <summary>Read-only tool request. A missing story targets the story open when the turn began.</summary>
public sealed record PluginAssistantChatToolCall(string Tool, string? Query = null, string? StoryId = null,
    string? SourceId = null, int? ChapterNumber = null, int Page = 0, string? VersionId = null)
{
    // Category and comma-separated stable source identities permit bounded batch lookups.
    public string? Category { get; init; }
    public string? SourceIds { get; init; }
}

public sealed record PluginAssistantChatToolResult(string Status, IReadOnlyList<PluginAssistantChatSource> Sources);

/// <summary>Revocable per-reply interface supplied only to the verified Kitty agent. No filesystem, web, or mutation access.</summary>
public interface IPluginAssistantChatTools
{
    Task<PluginAssistantChatToolResult> ReadAsync(PluginAssistantChatToolCall call, CancellationToken cancellationToken);
}

/// <summary>Optional capability marker; older host/backend combinations retain the original snapshot protocol.</summary>
public interface IPluginAssistantChatAgentService : IPluginAssistantChatService { }


/// <summary>Supports adaptive native routing, bounded inactivity and resumable read-only replies.</summary>
public interface IPluginAssistantChatHybridService : IPluginAssistantChatAgentService { }
