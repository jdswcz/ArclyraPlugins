namespace Arclyra.PluginSdk;

public enum PluginChapterImprovementKind
{
    FillMissingOutlineBeats,
    ExpandChapterDetails,
    SmoothSceneTransitions
}

/// <summary>Captured chapter text and author context. The service returns a proposal and cannot commit it.</summary>
public sealed record PluginChapterImprovementRequest(
    PluginChapterImprovementKind Kind,
    PluginAiGenerationRequest Chapter,
    string Outline,
    string Text);

public sealed record PluginChapterImprovementResult(string Text, string Status);

public interface IPluginChapterImprovementService
{
    bool IsReady { get; }

    Task<PluginChapterImprovementResult> ProposeAsync(PluginChapterImprovementRequest request,
        IProgress<PluginAiGenerationProgress> progress, CancellationToken cancellationToken);
}
