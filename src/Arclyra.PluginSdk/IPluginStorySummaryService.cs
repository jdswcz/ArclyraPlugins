namespace Arclyra.PluginSdk;

/// <summary>Identity of the selected local model, language and summary algorithm.</summary>
public sealed record PluginStorySummaryProfile(string Identity, string ModelName, string LanguageCode);

/// <summary>Complete historical prose, or only newly historical prose when PreviousSummary is supplied.
/// ExpectedIdentity prevents reuse across model/language changes. No manuscript is applied by this service.</summary>
public sealed record PluginStorySummaryRequest(string HistoricalText, string? PreviousSummary,
    int MaximumWords, string ExpectedIdentity);

/// <summary>A completed factual summary bound to the generation profile.</summary>
public sealed record PluginStorySummaryResult(string Text, string Identity);

/// <summary>Transient, unvalidated preview. Source counts describe completed input, never
/// a prediction of output length. Preview text must not be persisted or logged.</summary>
public sealed record PluginStorySummaryProgress(string Status, string? PreviewText = null,
    int CompletedSourceCharacters = 0, int TotalSourceCharacters = 0)
{
    public PluginAiStageProgress? StageProgress { get; init; }
}

/// <summary>Optional progress extension. Existing string-only consumers remain compatible.
/// Implementations marshal callbacks to their UI and discard previews on failure/cancellation.</summary>
public interface IPluginStorySummaryProgress : IProgress<string>
{
    void Report(PluginStorySummaryProgress value);
}

/// <summary>Host-mediated local Arclyra AI summaries. Requires ai.summarize. Missing components fail
/// without downloading or opening a chapter-generation workflow. Callers review results before applying them.</summary>
public interface IPluginStorySummaryService
{
    /// <summary>Preferred initial word ceiling for new summary requests (100–4,000).
    /// Explicit request budgets remain independent. Older providers default to 500.</summary>
    int PreferredMaximumWords => 500;

    Task<PluginStorySummaryProfile> GetProfileAsync(CancellationToken cancellationToken = default);
    Task<PluginStorySummaryResult> SummarizeAsync(PluginStorySummaryRequest request,
        IProgress<string>? progress = null, CancellationToken cancellationToken = default);
}
