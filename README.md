# Arclyra Plugin Developer Guide

This guide documents SDK **1.66.0** against Arclyra Writing Studio **master** build **286**. See [Compatibility and migration](sdk-compatibility.md) for the minimum host build for each API. [ArclyraWritingStudio master, build 286 (`1c3b854`)](https://github.com/jdswcz/ArclyraWritingStudio/commit/1c3b8544338ea22724897395ee65e02b0a3eb7af)

`src/Arclyra.PluginSdk` contains the SDK source and packaging helpers. [Sample projects and SDK recipes](SamplePlugins/README.md) show how to build against this version, including when you need to pack it locally.

Arclyra plugins extend Arclyra Writing Studio with optional commands, menu items, settings pages, workspace panels, story UI integrations, Smart Builder tools, AI-provider configuration helpers, and host-mediated data workflows. Plugins are distributed as `.arcplugin` packages, installed into the user's writable app-data area, discovered at runtime, and initialized through `Arclyra.PluginSdk`.

This repository contains SDK documentation and introductory samples for plugin developers. End-user plugin guides, provider setup instructions and plugin-specific release or qualification documentation are outside its scope. The SDK package README is intentionally short and links here for the full documentation. For working examples, build and inspect the sample plugins under `SamplePlugins/`.

## First setup steps

1. **Install the .NET 8 SDK.** Use a Windows development environment when the plugin contributes WPF UI.
2. **Create a .NET 8 class library.** Use `net8.0-windows` and enable WPF when the plugin contributes settings pages, panels, custom editors, or other WPF UI.
3. **Install `Arclyra.PluginSdk` from NuGet.** Add the SDK package from [NuGet](https://www.nuget.org/packages/Arclyra.PluginSdk/) using either the .NET CLI or Package Manager Console. To build against SDK 1.66.0 before it is on your feed, use the [local build and pack commands](#validation-command).

   ```bash
   dotnet add package Arclyra.PluginSdk
   ```

   ```powershell
   Install-Package Arclyra.PluginSdk
   ```

   Do not copy `Arclyra.PluginSdk.dll` into the final package; Arclyra supplies the SDK assembly at runtime so host and plugin use the same contract types.
4. **Implement `IArclyraPlugin`.** Keep `Id` stable and make it match `plugin.json`.
5. **Declare a `plugin.json` manifest.** Include entry assembly/type, version, host compatibility, and the least set of capabilities your plugin needs.
6. **Build and stage files under a `plugin/` folder.** Include `plugin/plugin.json`, your entry DLL, non-host managed dependencies, and required assets.
7. **Zip the staging folder and rename it to `.arcplugin`.** The archive root must contain the `plugin` folder. It may also contain root-level `plugin.package.json` signature metadata.
8. **Install in Arclyra.** Open **Plugins**, choose **Install Plugin**, select the `.arcplugin`, and let Arclyra validate, install, and reload plugins.
9. **Update by installing a newer package.** Keep the same plugin `id`; use an increasing `version` value.

Minimal project file for a WPF-capable plugin targeting this reference baseline (requires the matching package to be available in your configured feed):

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Arclyra.PluginSdk" Version="1.66.0" PrivateAssets="all" ExcludeAssets="runtime" />
  </ItemGroup>
</Project>
```

Minimal entry point:

```csharp
using Arclyra.PluginSdk;

namespace Example.WordTools;

public sealed class WordToolsPlugin : IArclyraPlugin
{
    public string Id => "com.example.arclyra.wordtools";

    public string Name => "Example Word Tools";

    public Task InitializeAsync(IPluginContext context, CancellationToken cancellationToken = default)
    {
        context.Logger.LogInformation("Example Word Tools initialized.");

        context.CommandRegistry.RegisterCommand(new PluginCommandRegistration(
            "com.example.arclyra.wordtools.sayHello",
            "Say Hello",
            _ =>
            {
                context.Logger.LogInformation("Hello from Example Word Tools.");
                return Task.CompletedTask;
            },
            "Writes a test message to the plugin log."));

        context.UiRegistry.RegisterMenuItem(new PluginMenuItemRegistration(
            "Tools/Plugins",
            "Example Word Tools",
            "com.example.arclyra.wordtools.sayHello"));

        return Task.CompletedTask;
    }

    public Task ShutdownAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
```

Minimal manifest:

```json
{
  "id": "com.example.arclyra.wordtools",
  "name": "Example Word Tools",
  "version": "1.0.0",
  "entryAssembly": "Example.WordTools.dll",
  "entryType": "Example.WordTools.WordToolsPlugin",
  "minHostVersion": "78.0",
  "description": "Adds example word-count utilities to Arclyra.",
  "author": "Example Studio",
  "website": "https://example.com/arclyra-wordtools",
  "capabilities": []
}
```

Build a sample plugin from this repository with:

```powershell
dotnet build SamplePlugins/Arclyra.PluginTemplate/Arclyra.PluginTemplate.csproj
```

## Documentation map

Read these pages for the API details that were split out of this root guide:

- [Terminology](terminology.md)
- [Capabilities](capabilities.md)
- [Story data API](story-data-api.md)
- [Native continuity memory](story-memory-api.md)
- [Local summary requests](story-summary-api.md)
- [Compilable SDK usage examples](SamplePlugins/Arclyra.SdkExamples/README.md)
- [Prompt context API](prompt-context-api.md)
- [Smart Builder API](smart-builder-api.md)
- [Local prompt review (SDK 1.34)](smart-builder-api.md#local-prompt-review-sdk-134--host-102)
- [AI generation API](ai-generation-api.md)
- [Persistent story conversations](conversations.md)
- [Chapter editor actions](editor-actions.md)
- [Reusable prompt-entry versions](prompt-entry-versions.md)
- [Ordinary plugins and Trusted Components](trusted-components.md)
- [SDK compatibility and migration](sdk-compatibility.md)
- [Automatic browser observation and story loading](ui-extension-api.md#automatic-browser-observation-and-story-loading-sdk-123--host-63)
- [Active browser automation](ui-extension-api.md#active-browser-automation-sdk-131--host-77)
- [UI extension API](ui-extension-api.md)
- [Host services API](host-services-api.md)
- [Kitty tutorials](host-services-api.md#kitty-tutorials-sdk-142--host-166)
- [First-party AI proposal services](trusted-components.md#first-party-ai-proposal-services)
- [Events API](events.md)
- [Lifecycle events](lifecycle-events.md)
- [Packaging](packaging.md)
- [Plugin signing tool](signtool.md)

## SDK additions since 1.31

**SDK 1.32 / host 86** adds optional `IPluginStorySummaryProgress` typed cumulative previews and completed-source counters. These are ephemeral and never authoritative. See [summary service](story-summary-api.md).

**SDK 1.33 / host 92** adds opt-in `RequireCurrentSourceSnapshot`, `IsSourceSnapshotCurrent`, `SourceSnapshotInvalidationToken` and `PluginAiGenerationIncompleteException`. Incomplete previews are never automatically saved; host 93 requires a new explicit decision before restart. See [source-bound generation](ai-generation-api.md#source-bound-generation-sdk-133--host-92).

**SDK 1.34 / host 102** adds `IPluginPromptReviewService`, bounded review targets and suggestions, and `RegisterPromptReviewer` available only to verified first-party components. Host 104 optionally supports cumulative validated findings through `IProgress<PluginPromptReviewResult>`. Host approval remains mandatory. See [local prompt review](smart-builder-api.md#local-prompt-review-sdk-134--host-102).

**SDK 1.35 / host 115** adds `PluginChapterDto.CurrentDraftId`, the stable identity of the structured revision supplying `CurrentDraftContent`. It is null for legacy-only generated text, even when the draft content is nonempty. The property does not expose unsaved editor text or serve as an edit-generation counter. See [story data snapshots](story-data-api.md#snapshot-reads).

**SDK 1.36 / host 134** adds verified-first-party `IPluginArclyraAiOnboarding` for first-launch local model setup. **SDK 1.37 / host 136** introduced the historical `RefusalRepair` setup stage. The current trusted installer prepares the recommended model and runtime from hardware checks and requests approval before downloading. The method retains its historical name. See [trusted onboarding](trusted-components.md#first-launch-ai-onboarding-sdk-136137--host-134136).

**SDK 1.38 / host 140** adds a verified-first-party local Kitty chat backend (`IPluginAssistantChatService`, request/source/turn/progress/result DTOs, `SupportsAssistantChat` and `RegisterAssistantChat`). It is read-only, source-bound and cancellable; it grants no chat/automation privileges to ordinary plugins. See [assistant chat](host-services-api.md#kitty-chat-sdk-138--host-140).

**SDK 1.39 / host 150** lets **ordinary plugins** register public static help topics for Arclyra Kitty using `IPluginContext.KittyHelp` and `PluginKittyHelpTopic`, with no extra capability. It does **not** expose Kitty conversations or story data to those plugins. See [Kitty help API](host-services-api.md#plugin-help-for-kitty-sdk-139--host-150).

**SDK 1.40 / host 159** adds [AI story creation](ui-extension-api.md#ai-story-creation-sdk-140--host-159) for verified Arclyra AI. **SDK 1.41 / host 162** adds recoverable warnings to the proposal result.

**SDK 1.42 / host 166** lets ordinary plugins register [Kitty tutorials](host-services-api.md#kitty-tutorials-sdk-142--host-166) with static guidance and disposable WPF view sessions.

**SDK 1.43 / host 167** adds [chapter outline generation](ui-extension-api.md#chapter-outline-generation-sdk-143--host-167). **SDK 1.44 / host 178** adds [prompt-detail drafting](ui-extension-api.md#create-prompt-detail-sdk-144--host-178). Both registrations require verified Arclyra AI, and the host owns review and saving.

**SDK 1.45 / host 194** adds numbered web evidence to [Kitty replies](host-services-api.md#kitty-web-research-sources-sdk-145--host-194). **SDK 1.48 / host 207** adds optional [Story Actions inference](host-services-api.md#kitty-story-actions-inference-sdk-148--host-207) on the verified chat backend.

**SDK 1.46 / host 195** adds [Prompt Detail Studio](ui-extension-api.md#prompt-detail-studio-sdk-146--host-195). **SDK 1.47 / host 206** adds Markdown, plain text, and preservation of existing structure. **SDK 1.50 / host 220** added thinking override fields that the current Arclyra AI retains for binary compatibility.

**SDK 1.49 / host 209** extends chapter outline generation with plain text and numbered scenes. **SDK 1.51 / host 229** adds [chapter improvement proposals](ui-extension-api.md#chapter-improvement-sdk-151--host-229) for verified Arclyra AI and [optional chapter generation metadata](ai-generation-api.md#chapter-outline-and-editor-activity-sdk-151--host-229) for direct generators.

**SDK 1.52–1.55** add trusted model selection during [first-launch setup](trusted-components.md#first-launch-ai-onboarding-sdk-136137--host-134136), [local illustrations](ui-extension-api.md#local-story-illustrations-sdk-153--host-234) and [structured plain-text proposals](ui-extension-api.md#structured-plain-text-sdk-154155--host-237241) in Prompt Detail Studio.

**SDK 1.56–1.58** add the trusted [story audio studio](ui-extension-api.md#local-story-audio-sdk-156--host-243), a shared [download confirmation dialog](host-services-api.md#download-confirmation-sdk-157--host-245) and a workspace encryption status flag for protected storage consumers.

**SDK 1.59–1.61** extend verified Kitty chat with [on-demand context, reply continuation and model selection for Story Actions](host-services-api.md#adaptive-kitty-context-sdk-159--host-248). **SDK 1.62–1.63** let the trusted audio studio persist speaker and delivery directions and author-approved wording for synthesis.

**SDK 1.64 / host 265** lets the trusted audio studio save author-approved expression presets for whole passages and selected words. See [story audio expression directions](story-data-api.md#story-audio-expression-directions-sdk-164--host-265).

**SDK 1.65 / host 274** adds measured [current-stage progress](ai-generation-api.md#current-stage-progress-sdk-165--host-274) for direct generation and summary requests.

**SDK 1.66 / host 278** adds [`IPluginStorySummaryService.PreferredMaximumWords`](story-summary-api.md#preferred-summary-word-ceiling-sdk-166--host-278) for initializing a summary's word budget.

The SDK package version differs from host version. The assembly identity remains `1.2.0.0`. On older hosts, optional services or callbacks may be missing; use minimum-host checks as well as feature checks.

## Runtime and lifecycle model

- Plugins are managed .NET assemblies loaded in-process into collectible plugin load contexts.
- Arclyra creates the plugin type named by `entryType`, calls `InitializeAsync(IPluginContext, CancellationToken)`, and later calls `ShutdownAsync(CancellationToken)` before unload, reload, uninstall, or replacement.
- Initialize quickly. Register commands/UI/services, then return. Move long-running work to cancellable plugin-owned tasks.
- Release long-lived resources in `ShutdownAsync`: event subscriptions, timers, background tasks, cancellation sources, WPF controls, delegates, static references, and unmanaged resources.
- Unload is best-effort. Any remaining strong reference to plugin-defined types can keep the assembly loaded until references are cleared or the process exits.

## Install, data, and package locations

Arclyra stores plugins in writable application data rather than under the app install directory.

| Distribution | Plugin install root | Plugin data root |
| --- | --- | --- |
| Classic installer / unpackaged app | `%LocalAppData%\Arclyra\Plugins` | `%LocalAppData%\Arclyra\PluginData` |
| MSIX / Store packaged app | `ApplicationData.Current.LocalFolder.Path\Plugins` | `ApplicationData.Current.LocalFolder.Path\PluginData` |

Each plugin is installed in a safe directory name derived from its manifest `id`, such as `%LocalAppData%\Arclyra\Plugins\com.example.arclyra.wordtools`. Plugin data should use a matching folder under `PluginData`.

Do not write plugins into `Program Files`, the executable folder, the MSIX package install directory, or `AppContext.BaseDirectory`. These locations may be read-only, replaced by updates, or unavailable for packaged apps.

## `.arcplugin` package format and validation

A `.arcplugin` is a ZIP archive. The archive root must contain:

- `plugin/plugin.json`;
- the plugin entry assembly named by `entryAssembly`;
- copy-local managed dependencies not supplied by Arclyra;
- assets and content files required at runtime;
- optionally, `plugin.package.json` at the archive root for package signature metadata.

Arclyra validates packages before installation. Packages are rejected when they:

- exceed 100 MB compressed;
- exceed 250 MB after extraction;
- contain more than 2,000 files;
- contain duplicate, absolute, invalid, traversal, or symbolic-link entries;
- include root entries other than `plugin/` and optional `plugin.package.json`;
- put `plugin.json` anywhere except `plugin/plugin.json`;
- declare invalid entry assembly/type paths;
- request reserved capabilities that are not accepted in production manifests.

See [Packaging](packaging.md) for complete packaging, validation, and distribution details.

## Manifest reference

`plugin.json` is a UTF-8 JSON object.

| Field | Required | Notes |
| --- | --- | --- |
| `id` | Yes | Stable plugin identifier. Reverse-DNS style is recommended. Used for install/data folder names, so avoid path separators and invalid Windows file-name characters. |
| `name` | Yes | Human-readable display name. |
| `version` | Yes | Parseable by `System.Version`, for example `1.0.0`. |
| `entryAssembly` | Yes | Relative path from the installed plugin folder to the plugin DLL. Absolute paths and paths escaping the plugin folder are rejected. |
| `entryType` | Yes | Fully qualified .NET type name implementing `Arclyra.PluginSdk.IArclyraPlugin`. |
| `minHostVersion` | Recommended | Minimum Arclyra host version, parseable by `System.Version`. |
| `trustedComponent` | First-party only | Declares the expected trusted profile, never authority. Any declaration requires a dedicated host-pinned signature and allowlisted identity; ordinary plugins omit this field. See [Trusted Components](trusted-components.md). |
| `description` | Optional | Short user-facing description. |
| `author` | Optional | Plugin author or organization. |
| `website` | Optional | Support, documentation, or project URL. |
| `license` | Optional | License metadata displayed during review/distribution. |
| `capabilities` | Recommended | Array of stable capability names requested by the plugin. Request only what you use. |
| `capabilityExplanations` | Optional | Object whose keys are declared capability names and whose values explain why the plugin requests each capability. Matching is case-sensitive and shown in capability review lists. |
| `assemblyReferenceExplanations` | Optional | Object whose keys are referenced assembly names and whose values explain why the plugin references that library. Matching is case-insensitive and shown in the enable-review library list when static analysis finds the assembly. |

Legacy aliases may be accepted for older packages (`assembly`, `entryPoint`, and `minimumArclyraVersion`), but new plugins should use `entryAssembly`, `entryType`, and `minHostVersion`.

## Capabilities and security

> [!WARNING]
> Arclyra plugins are trusted code. They are .NET DLLs loaded in-process by Arclyra and are not sandboxed, isolated by permissions, or run in a separate security boundary. A plugin can execute arbitrary code with the same Windows user privileges as Arclyra, including reading and writing user-accessible files, starting processes, loading native code, using the network, and interacting with Arclyra process memory.

Capabilities are a host-facing declaration and a service gate for Arclyra SDK APIs. They help users and the host understand intended access, but they are not an operating-system sandbox. Follow least privilege, explain why each capability is needed with `capabilityExplanations`, and avoid surprising background behavior.

The stable capability list, reserved capabilities, and guidance for least-privilege manifests live in [Capabilities](capabilities.md).

## Plugin signatures

Arclyra packages may include root-level `plugin.package.json` signature metadata for the contents of the `plugin/` folder. Signing is intended to let Arclyra associate a package with a known developer identity and detect package tampering.

If you wish to sign your plugins, contact Arclyra at **developers@arclyra.app**. We will provide the current signing requirements and developer onboarding details. Do not invent your own signature metadata format for public distribution.

For signing-tool usage, see [Plugin signing tool](signtool.md).

First-party Trusted Components use a separate host-verified identity/signing profile;
ordinary developer signatures cannot grant it. The additive first-party UI contract grants no authority by itself;
ordinary contexts return null. See [Trusted Components](trusted-components.md) for its
identity and authority boundary.

## Native dependencies and Store/MSIX considerations

Managed dependencies can usually live beside the plugin DLL. Native DLLs require extra caution:

- declare `nativeDependencies` in the manifest;
- match Arclyra's process architecture;
- test classic and MSIX/Store builds early;
- account for Windows packaged-app policy and code-integrity behavior;
- document prerequisites such as VC++ runtime components;
- prefer pure managed dependencies for Store-compatible plugins when possible.

## Compatibility and versioning guidance

- Keep plugin ids stable forever. Changing `id` makes Arclyra treat the package as a different plugin.
- Use semantic-ish `System.Version` values such as `1.2.3`.
- Set `minHostVersion` when you depend on newer SDK APIs or host behavior.
- Keep plugin-owned configuration ids stable so updates modify existing AI providers instead of adding duplicates.
- Treat host DTOs as snapshots. Re-read data when acting on stale UI or event context.
- Prefer additive changes to your own plugin data files to keep user data upgradeable.

## Developer checklist before distribution

- [ ] Manifest id, entry assembly, entry type, version, and minimum host version are correct.
- [ ] `IArclyraPlugin.Id` matches `plugin.json` `id`.
- [ ] The package does not include `Arclyra.PluginSdk.dll`.
- [ ] Capabilities are minimal and documented.
- [ ] Startup does not block the UI thread.
- [ ] Shutdown disposes subscriptions, background work, timers, and unmanaged resources.
- [ ] Package installs cleanly from the Plugins screen.
- [ ] Reload/uninstall/reinstall flows work.
- [ ] Plugin data is written only to a user-writable plugin-specific location.
- [ ] Browser automation scripts, network behavior, and native dependencies are disclosed to users.
- [ ] If signing is desired, you have contacted **developers@arclyra.app** for signing requirements.

## Validation command

On Windows with .NET 8, build the SDK and create a local NuGet package:

```bash
dotnet build src/Arclyra.PluginSdk/Arclyra.PluginSdk.csproj -c Release
dotnet pack src/Arclyra.PluginSdk/Arclyra.PluginSdk.csproj -c Release -o artifacts/nuget -p:GeneratePackageOnBuild=false
```

If the matching version is not available from NuGet, add the local output as a package source:

```powershell
dotnet nuget add source "C:\path\to\ArclyraPlugins\artifacts\nuget" --name ArclyraLocal
```

Reference SDK `1.66.0` from your configured feed or build against the local SDK project. Set `minHostVersion` to the newest feature your plugin calls, using the [compatibility table](sdk-compatibility.md). Do not bundle `Arclyra.PluginSdk.dll` in the final `.arcplugin`. Local pack is not NuGet publication.
