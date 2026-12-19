namespace Arclyra.PluginSdk;

/// <summary>First-party local image generation. The host owns the story, preview and storage.</summary>
public interface IPluginStoryImageService
{
    IReadOnlyList<PluginStoryImageModel> Models { get; }
    string DefaultModelId { get; }
    bool IsInstalled(string modelId);
    long GetDownloadBytes(string modelId);
    PluginDownloadRequirements? GetDownloadRequirements(string modelId) => null;
    Task InstallAsync(string modelId, IProgress<PluginStoryImageProgress> progress, CancellationToken cancellationToken);
    Task<byte[]> GenerateAsync(PluginStoryImageRequest request, IProgress<PluginStoryImageProgress> progress,
        CancellationToken cancellationToken);
}

public sealed record PluginStoryImageModel(string Id, string Name, string Attribution, bool SupportsNegativePrompt);

public sealed record PluginStoryImageRequest(
    string ModelId, string Prompt, string? NegativePrompt, int Width, int Height, uint? Seed);

public sealed record PluginStoryImageProgress(string Stage, double? Fraction = null);
