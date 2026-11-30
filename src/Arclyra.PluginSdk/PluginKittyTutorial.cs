using System.Windows;

namespace Arclyra.PluginSdk;

/// <summary>A plain-text tour step, anchored to a named element in the attached root's namescope.</summary>
/// <param name="StateId">A plugin-local workflow state. Steps in other states are not presented.</param>
public sealed record PluginKittyTutorialStep(string Id, string StateId, string TargetName, string Message);

/// <summary>A plugin-owned tutorial. Register during initialization; up to 12 tours and 32 steps per tour.</summary>
public sealed record PluginKittyTutorial(string Id, string Title, IReadOnlyList<PluginKittyTutorialStep> Steps);

/// <summary>Optional, read-only Kitty guidance. Registration grants no story access or action authority.</summary>
public interface IPluginKittyTutorialRegistry
{
    void Register(PluginKittyTutorial tutorial);

    /// <summary>Attach on the root's UI thread after initialization. Dispose on unload/close.
    /// Only loaded, visible roots in the active main window can present guidance.</summary>
    IPluginKittyTutorialSession Attach(string tutorialId, FrameworkElement root);
}

/// <summary>A tour attached to one UI instance. All calls must use the root's UI thread.</summary>
public interface IPluginKittyTutorialSession : IDisposable
{
    /// <summary>Select a registered workflow state. Kitty's Next/Back only navigate explanations;
    /// they never press application buttons or start generation.</summary>
    void SetState(string stateId);
}
