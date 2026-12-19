namespace Arclyra.PluginSdk;

/// <summary>First-party local inference and workspace-scoped preferences for the host-owned Studio.</summary>
public interface IPluginPromptDetailStudioService
{
    bool IsReady { get; }
    PluginPromptDetailStudioOptions Options { get; }
    IReadOnlyList<PluginPromptDetailSource> GetSources(PluginPromptDetailTarget target, string instructions);
    PluginPromptDetailPrompt Preview(PluginPromptDetailStudioRequest request);
    Task<PluginPromptDetailStudioResult> GenerateAsync(PluginPromptDetailStudioRequest request,
        IProgress<PluginPromptDetailStudioProgress> progress, CancellationToken cancellationToken);
    Task<PluginPromptDetailPresets> LoadPresetsAsync(CancellationToken cancellationToken);
    Task SavePresetsAsync(PluginPromptDetailPresets presets, CancellationToken cancellationToken);
}

public enum PluginPromptDetailOperation { Create, Improve, Expand, Simplify, CheckConsistency, CustomChange, FindMissingDetails, MakeMoreSpecific }
public enum PluginPromptDetailDepth { Brief, Standard, Detailed, Exhaustive }
public enum PluginPromptDetailCreativity { Strict, Balanced, Creative }
public enum PluginPromptDetailResearch { UseSetting, Off, Automatic, Always }
public enum PluginPromptDetailOutputFormat { Markdown, PlainText, StructuredPlainText }
public enum PluginPromptDetailRole { WorldRule, RelatedEntity, Background, WritingGuidance }
public enum PluginPromptDetailStatus { Unspecified, EstablishedCanon, Planned, OptionalUnused }

public sealed record PluginPromptDetailLanguage(string Code, string Name);
public sealed record PluginPromptDetailStudioOptions(IReadOnlyList<PluginPromptDetailLanguage> Languages,
    bool SupportsNativeThinking, bool SupportsProtectedPresets)
{
    public bool SupportsOutputFormatting { get; init; }
    public bool SupportsStructuredPlainText { get; init; }
    /// <summary>Retained for compatibility. Arclyra AI no longer exposes a Studio-specific thinking override.</summary>
    public bool? NativeThinkingEnabledByDefault { get; init; }
}
public sealed record PluginPromptDetailSourceVersion(string Id, string Name, string Text);
public sealed record PluginPromptDetailSource(string Key, string Name, string Category, PluginSelectionScope Scope,
    string Text, PluginPromptDetailRole Role, PluginPromptDetailStatus Status, int Relevance, string Reason,
    bool Recommended)
{
    public IReadOnlyList<PluginPromptDetailSourceVersion> Versions { get; init; } = [];
    public string? ActiveVersionId { get; init; }
}

/// <summary>Snapshot of the editable fields. Global targets have no originating StoryId.</summary>
public sealed record PluginPromptDetailTarget(PluginGenerationEntryType Type, PluginSelectionScope Scope,
    string? StoryId, string? EntryId, string? VersionId, string? VersionName,
    PluginPromptDetailDraftResult Original, bool IsCreate)
{
    public string? ExcludedSourceKey { get; init; }
    public IReadOnlyList<string> ExistingVersionNames { get; init; } = [];
    public IReadOnlyList<string> RequiredItemIds { get; init; } = [];
    public IReadOnlyList<PluginPromptDetailSource> AdditionalSources { get; init; } = [];
}

public sealed record PluginPromptDetailSettings(PluginPromptDetailOperation Operation, PluginPromptDetailDepth Depth,
    PluginPromptDetailCreativity Creativity, IReadOnlyList<string> Focus,
    PluginPromptDetailResearch Research = PluginPromptDetailResearch.UseSetting,
    bool PreserveFacts = true, string? Language = null, bool Thinking = true, int? OutputTokens = null)
{
    public PluginPromptDetailOutputFormat OutputFormat { get; init; }
    public bool PreserveStructure { get; init; }
}

public sealed record PluginPromptDetailStudioRequest(PluginPromptDetailTarget Target,
    PluginPromptDetailSettings Settings, string Instructions, PluginPromptDetailDraftResult Working,
    IReadOnlyList<PluginPromptDetailSource> Context)
{
    public string? Revision { get; init; }
    public string? Selection { get; init; }
    public string? BeforeSelection { get; init; }
    public string? AfterSelection { get; init; }
    public string? UserPromptOverride { get; init; }
    /// <summary>Retained for compatibility. Arclyra AI ignores this value and uses its global setting.</summary>
    public bool? NativeThinkingOverride { get; init; }

    /// <summary>Whether the current editable detail provides the layout for the proposal.</summary>
    public bool PreservesWorkingStructure => Selection is null && Settings.PreserveStructure
        && !string.IsNullOrWhiteSpace(Working.Text);

    /// <summary>Whether the selected plain-text format applies to the whole proposal.</summary>
    public bool UsesPlainText => Selection is null && !PreservesWorkingStructure
        && Settings.OutputFormat is PluginPromptDetailOutputFormat.PlainText or PluginPromptDetailOutputFormat.StructuredPlainText;

    /// <summary>Whether to apply the compact structured format to the whole proposal.</summary>
    public bool UsesStructuredPlainText => UsesPlainText && Settings.OutputFormat == PluginPromptDetailOutputFormat.StructuredPlainText;
}

public sealed record PluginPromptDetailPrompt(string System, string User, IReadOnlyList<string> Omitted, int OutputTokens);
public sealed record PluginPromptDetailFinding(string Classification, string Question, string Explanation,
    string Area, string Importance, string Suggestion);
public sealed record PluginPromptDetailStudioProgress(string Status, string? Markdown = null, string? Thinking = null);
public sealed record PluginPromptDetailResearchSource(string Title, string Url);
public sealed record PluginPromptDetailStudioResult(PluginPromptDetailDraftResult? Proposal,
    IReadOnlyList<PluginPromptDetailFinding> Findings, PluginPromptDetailPrompt Prompt,
    IReadOnlyList<PluginPromptDetailResearchSource> Sources)
{
    public bool IsPlainTextProposal { get; init; }
    /// <summary>Optional review status for a recovered proposal with incomplete content or formatting.</summary>
    public string? ProposalNotice { get; init; }
}

public sealed record PluginPromptDetailPreset(string Id, string Name, PluginGenerationEntryType Type,
    PluginPromptDetailSettings Settings, string Instructions);
public sealed record PluginPromptDetailPresets(IReadOnlyList<PluginPromptDetailPreset> Custom,
    IReadOnlyDictionary<PluginGenerationEntryType, string> Defaults);
