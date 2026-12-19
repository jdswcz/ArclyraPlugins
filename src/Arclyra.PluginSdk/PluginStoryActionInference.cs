namespace Arclyra.PluginSdk;

/// <summary>Optional inference interface implemented by a verified Kitty chat backend.
/// The host supplies the prompt and validates the result. This contract grants no access to story data or mutations.</summary>
public interface IPluginStoryActionInference
{
    /// <summary>Keeps one writing model for a host-owned Story Actions workflow, including calls to other writing tools.
    /// The optional model identity comes from the current verified Kitty reply. The host retains all validation and approval.
    /// </summary>
    Task<T> RunStoryActionsAsync<T>(string? replyModelIdentity,
        Func<CancellationToken, Task<T>> run, IProgress<PluginAssistantChatProgress>? progress, CancellationToken cancellationToken) =>
        run(cancellationToken);

    Task<string> CompleteStoryActionAsync(PluginStoryActionInferenceRequest request,
        IProgress<PluginAssistantChatProgress>? progress, CancellationToken cancellationToken);
}

public sealed record PluginStoryActionInferenceRequest(string Instructions, string Input, string? Grammar,
    int MaximumTokens, bool Creative);
