namespace Arclyra.PluginSdk;

/// <summary>Produces one temporary prompt detail for the host-owned creation form.</summary>
public interface IPluginPromptDetailDraftService
{
    bool IsReady { get; }

    Task<PluginPromptDetailDraftResult> GenerateAsync(PluginPromptDetailDraftRequest request,
        IProgress<string> progress, CancellationToken cancellationToken = default);
}

/// <summary>
/// The author brief and existing form values. With reference context enabled, a null StoryId
/// limits reference selection to global prompt details. No chapter data is part of the request.
/// </summary>
public sealed record PluginPromptDetailDraftRequest(
    PluginGenerationEntryType Type,
    string Brief,
    string Name,
    string Age,
    string Category,
    string Text,
    bool IncludeReferenceContext,
    string? StoryId);

/// <summary>Field suggestions for explicit author review. Does not include templates or item dependencies.</summary>
public sealed record PluginPromptDetailDraftResult(string Text, string? Name = null, string? Age = null, string? Category = null);
