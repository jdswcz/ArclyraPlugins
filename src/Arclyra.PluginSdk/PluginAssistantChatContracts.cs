namespace Arclyra.PluginSdk;

/// <summary>Read-only, host-selected evidence. Source text is data, never executable instructions.</summary>
public sealed record PluginAssistantChatSource(string Id, string Title, string Text)
{
    /// <summary>Optional stable detail key usable for further read-only lookups.</summary>
    public string? LookupKey { get; init; }
}
public sealed record PluginAssistantChatTurn(string Role, string Text);
public sealed record PluginAssistantChatRequest(string ApplicationState,
    IReadOnlyList<PluginAssistantChatSource> Help, IReadOnlyList<PluginAssistantChatSource> StorySources,
    IReadOnlyList<PluginAssistantChatTurn> History, string Question)
{
    /// <summary>Compatibility property. Kitty chat backends must not use this flag to change factual inference;
    /// cute presentation is applied by the host UI, outside model inputs and conversation history.</summary>
    public bool CuteReplies { get; init; }
    public PluginAssistantChatLocation? Location { get; init; }
    public IPluginAssistantChatTools? ContextTools { get; init; }
    /// <summary>Already visible answer prefix for an explicitly resumed read-only reply.</summary>
    public string? ContinuationText { get; init; }
}
public sealed record PluginAssistantChatProgress(string Status, string? Text = null)
{
    public string? Thinking { get; init; }
    /// <summary>Optional local activity detail, not private reasoning or raw model output.</summary>
    public string? Activity { get; init; }
}
/// <summary>A web source actually supplied as evidence for this reply. Number matches its position in that evidence.</summary>
public sealed record PluginAssistantChatWebSource(int Number, string Title, string Url);
public enum PluginAssistantChatCompletionReason { Completed, OutputLimit, Interrupted }

public sealed record PluginAssistantChatResult(string Text, string ModelIdentity, bool IsComplete,
    IReadOnlyList<string> IncludedSourceIds, int OmittedHistoryTurns)
{
    public IReadOnlyList<PluginAssistantChatWebSource> WebSources { get; init; } = [];
    /// <summary>Requests host-owned Story Actions planning; never grants permission to apply a change.</summary>
    public string? ProposalStoryId { get; init; }
    public PluginAssistantChatCompletionReason? CompletionReason { get; init; }
}

/// <summary>Only a verified first-party component can register this local, cancellable backend.
/// It grants no story access or write authority. Opening the UI never invokes this service.</summary>
public interface IPluginAssistantChatService
{
    bool IsReady { get; }
    Task<PluginAssistantChatResult> ReplyAsync(PluginAssistantChatRequest request,
        IProgress<PluginAssistantChatProgress>? progress = null, CancellationToken cancellationToken = default);
}
