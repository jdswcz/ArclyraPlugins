namespace Arclyra.PluginSdk;

/// <summary>Read-only generation of temporary proposals. The host owns review and author-approved application.</summary>
public interface IPluginStoryCreationService
{
    bool IsReady { get; }

    Task<PluginStoryCreationResult> GenerateAsync(PluginStoryCreationRequest request,
        IProgress<string>? progress = null, CancellationToken cancellationToken = default);
}

public enum PluginStoryCreationCategory { Foundation, Characters, WritingGuidelines, WorldDetails, Items }
public enum PluginStoryCreationKind { Title, Premise, Character, WritingGuideline, WorldDetail, Item }

/// <summary>Transient proposal identity, never a persisted story/entry identity. Locations use the existing Item model.</summary>
public sealed record PluginStoryCreationDetail(string Id, PluginStoryCreationKind Kind, string Name, string Text,
    string Age = "", bool IsLocation = false);

/// <summary>One category or one alternative, with the complete brief and an immutable snapshot of the other proposals.</summary>
public sealed record PluginStoryCreationRequest(string Brief, string? LanguageName, PluginStoryCreationCategory Category,
    IReadOnlyList<PluginStoryCreationDetail> Context)
{
    public PluginStoryCreationDetail? Target { get; init; }
    public string? RevisionInstruction { get; init; }
}

public sealed record PluginStoryCreationResult(IReadOnlyList<PluginStoryCreationDetail> Details)
{
    /// <summary>Recoverable omissions or compatibility notices; never silently apply a rejected proposal.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];
}

public static class PluginStoryCreationLimits
{
    public const int BriefCharacters = 16000;
    public const int DetailCharacters = 1800;
    public const int NameCharacters = 100;
    public const int DetailsPerCategory = 6;
    public const int TotalDetails = 40;
    public const int RevisionCharacters = 2000;
}
