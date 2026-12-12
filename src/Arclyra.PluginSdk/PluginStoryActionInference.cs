namespace Arclyra.PluginSdk;

/// <summary>Optional inference interface implemented by a verified Kitty chat backend.
/// The host supplies the prompt and validates the result. This contract grants no access to story data or mutations.</summary>
public interface IPluginStoryActionInference
{
    Task<string> CompleteStoryActionAsync(PluginStoryActionInferenceRequest request,
        IProgress<PluginAssistantChatProgress>? progress, CancellationToken cancellationToken);
}

public sealed record PluginStoryActionInferenceRequest(string Instructions, string Input, string? Grammar,
    int MaximumTokens, bool Creative);
