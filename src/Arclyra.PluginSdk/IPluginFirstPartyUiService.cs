using System.Windows;

namespace Arclyra.PluginSdk;

/// <summary>
/// Narrow first-party placement issued only to a host-verified, allowlisted Arclyra AI component.
/// Manifest capabilities and ordinary developer signatures cannot obtain this service.
/// </summary>
public interface IPluginFirstPartyUiService
{
    /// <summary>Registers the single dedicated AI surface, including its setup and settings.
    /// The factory runs on the host UI dispatcher and must return fresh content.</summary>
    void RegisterArclyraAiPanel(Func<FrameworkElement> createContent);

    /// <summary>Requests opening/focusing the host-owned Arclyra AI window.</summary>
    void OpenArclyraAiPanel();

    /// <summary>
    /// Current host-verified ARCLYRA_DEV status for trusted, first-party diagnostics.
    /// Older hosts fail closed; this does not grant component signing or loading trust.
    /// </summary>
    bool IsDeveloperModeEnabled => false;

    /// <summary>Registers the verified local summary utility. Revoked on component unload.</summary>
    void RegisterStorySummarizer(IPluginStorySummaryService service)
        => throw new NotSupportedException("Local summary registration requires Arclyra 70 or newer.");

    /// <summary>Registers a read-only local reviewer for the host-owned Smart Builder approval surface.</summary>
    void RegisterPromptReviewer(IPluginPromptReviewService service)
        => throw new NotSupportedException("Prompt review requires Arclyra 102 or newer.");

    /// <summary>Whether this trusted host can store and display generated story images.</summary>
    bool SupportsStoryImages => false;

    /// <summary>Registers a byte-only, local image backend. The host owns all workspace paths and credentials.</summary>
    void RegisterStoryImageGenerator(IPluginStoryImageService service)
        => throw new NotSupportedException("Story images require Arclyra 234 or newer.");

    /// <summary>Opens the host image generator with a story picker on its dispatcher.</summary>
    void OpenStoryImageGenerator() { }

    /// <summary>Whether this trusted host exposes audio actions in Story tools.</summary>
    bool SupportsStoryAudio => false;

    /// <summary>Registers a read-only local narration studio. Revoked on component unload.</summary>
    void RegisterStoryAudioStudio(IPluginStoryAudioStudio studio)
        => throw new NotSupportedException("Story audio requires Arclyra 243 or newer.");

    /// <summary>Older hosts do not expose Kitty chat registration.</summary>
    bool SupportsAssistantChat => false;

    /// <summary>Registers the local read-only Kitty backend. Revoked on component unload.</summary>
    void RegisterAssistantChat(IPluginAssistantChatService service)
        => throw new NotSupportedException("Kitty chat requires Arclyra 140 or newer.");

    /// <summary>Older hosts keep the ordinary new-story wizard.</summary>
    bool SupportsStoryCreation => false;

    /// <summary>Registers read-only story-detail generation for the host-owned new-story approval surface.</summary>
    void RegisterStoryCreator(IPluginStoryCreationService service)
        => throw new NotSupportedException("AI story creation requires Arclyra 159 or newer.");

    /// <summary>Older hosts keep the manual prompt-detail creation form.</summary>
    bool SupportsPromptDetailDrafts => false;

    /// <summary>Registers local drafting for the host-owned Create prompt detail form.</summary>
    void RegisterPromptDetailDrafter(IPluginPromptDetailDraftService service)
        => throw new NotSupportedException("Prompt-detail drafts require Arclyra 178 or newer.");

    /// <summary>Whether this host offers the shared, host-owned Prompt Detail Studio.</summary>
    bool SupportsPromptDetailStudio => false;

    void RegisterPromptDetailStudio(IPluginPromptDetailStudioService service)
        => throw new NotSupportedException("Prompt Detail Studio requires Arclyra 195 or newer.");

    /// <summary>Opens the Studio for an existing guarded Prompt setup action.</summary>
    Task OpenPromptDetailStudioAsync(PluginEntryManagementActionContext action)
        => throw new NotSupportedException("Prompt Detail Studio requires Arclyra 195 or newer.");

    /// <summary>Older hosts keep the manual chapter outline workflows.</summary>
    bool SupportsChapterOutlineGeneration => false;

    /// <summary>Registers local planning for the host-owned Chapter Outline Generator.</summary>
    void RegisterChapterOutlineGenerator(IPluginChapterOutlineService service)
        => throw new NotSupportedException("Chapter outline generation requires Arclyra 167 or newer.");
    /// <summary>Whether the host can review and apply local chapter improvement proposals.</summary>
    bool SupportsChapterImprovement => false;

    /// <summary>Registers a proposal-only service. Available on host 229 and newer.</summary>
    void RegisterChapterImprover(IPluginChapterImprovementService service)
        => throw new NotSupportedException("Chapter improvement requires Arclyra 229 or newer.");
}
