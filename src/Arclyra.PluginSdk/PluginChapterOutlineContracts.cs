namespace Arclyra.PluginSdk;

/// <summary>Generates temporary chapter plans. Only the host can approve or save an outline.</summary>
public interface IPluginChapterOutlineService
{
    bool IsReady { get; }

    /// <summary>Whether the generator accepts output formats other than Markdown.</summary>
    bool SupportsOutputFormats => false;

    Task<PluginChapterOutlineResult> GenerateAsync(PluginChapterOutlineRequest request,
        IProgress<PluginChapterOutlineProgress> progress, CancellationToken cancellationToken = default);
}

public enum PluginChapterOutlineMode { Generate, Continue, Expand, Revise, Alternatives }
public enum PluginChapterOutlineDetail { Brief, Detailed, SceneByScene }
public enum PluginChapterOutlineFreedom { Close, Balanced, Explore }
public enum PluginChapterOutlineOutputFormat { Markdown, PlainText, NumberedSceneList }

public sealed record PluginChapterOutlineSource(string Label, string Text);

public sealed record PluginChapterOutlineRequest(
    PluginChapterOutlineMode Mode,
    int ChapterNumber,
    string ChapterOutline,
    string AuthorInstructions,
    PluginChapterOutlineDetail Detail,
    PluginChapterOutlineFreedom Freedom,
    bool PreserveStoryFacts,
    IReadOnlyList<PluginChapterOutlineSource> Context)
{
    public PluginChapterOutlineOutputFormat OutputFormat { get; init; } = PluginChapterOutlineOutputFormat.Markdown;
    public string? SelectedDirection { get; init; }
    public string? PreviousProposal { get; init; }
    public string? RevisionInstruction { get; init; }
}

/// <summary>Streaming outline text in the requested format. The Markdown property name is retained for compatibility.</summary>
public sealed record PluginChapterOutlineProgress(string Status, string? Markdown = null, string? Thinking = null);

public sealed record PluginChapterOutlineDirection(string Title, string Description)
{
    public override string ToString() => $"{Title}\n{Description}";
}

/// <summary>Either outline text in the requested format or three directions awaiting author selection.</summary>
public sealed record PluginChapterOutlineResult(string? Markdown, IReadOnlyList<PluginChapterOutlineDirection> Directions);
