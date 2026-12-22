using System.Windows;

namespace Arclyra.PluginSdk;

/// <summary>Read-only, explicitly requested manuscript snapshot and any saved audio directions for it.</summary>
public sealed record PluginStoryAudioChapter(string Id, int Number, string Text, string Source)
{
    public IReadOnlyList<PluginStoryAudioDirection> Directions { get; init; } = [];
}

/// <summary>Audio directions for a one-based passage within a chapter snapshot.</summary>
public sealed record PluginStoryAudioDirection(int Passage, string SpeakerId, string DeliveryId)
{
    /// <summary>Author-approved text for speech synthesis only, or null to speak the original passage.</summary>
    public string? SpokenText { get; init; }
    /// <summary>Optional local acting preset, independent of pacing and speaker.</summary>
    public string? ExpressionId { get; init; }
    /// <summary>Author-approved non-overlapping UTF-16 ranges relative to SpokenText or the source passage.</summary>
    public IReadOnlyList<PluginStoryAudioExpressionSpan>? ExpressionSpans { get; init; }
}
public sealed record PluginStoryAudioExpressionSpan(int Start, int Length, string ExpressionId);

public sealed record PluginStoryAudioCharacter(string Id, string Name, string? Description)
{
    public string? Age { get; init; }
    public bool IsGlobal { get; init; }
}

public sealed record PluginCharacterVoiceTarget(string? StoryId, string CharacterId, string Name,
    string? Age, string? Description);
public sealed record PluginStoryAudioRequest(string StoryId, string StoryName,
    IReadOnlyList<PluginStoryAudioChapter> Chapters, IReadOnlyList<PluginStoryAudioCharacter> Characters,
    bool Audiobook)
{
    /// <summary>Replaces audio directions for the supplied chapters of this request in the active workspace.</summary>
    public Func<IReadOnlyDictionary<string, IReadOnlyList<PluginStoryAudioDirection>>, CancellationToken, Task>?
        SaveDirectionsAsync { get; init; }
}

/// <summary>First-party local audio studio. Invoked only by an explicit host story action.</summary>
public interface IPluginStoryAudioStudio
{
    void Open(PluginStoryAudioRequest request, Window? owner);

    /// <summary>Creates the trusted character voice editor for the current host selection.</summary>
    FrameworkElement? CreateCharacterVoiceEditor(PluginCharacterVoiceTarget target, Func<bool> isCurrent) => null;
}
