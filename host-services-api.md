# Host services API

`IPluginContext` is the root object Arclyra passes to `IArclyraPlugin.InitializeAsync`. It exposes host metadata and capability-gated services. Keep a reference only while your plugin is running, and release subscriptions or UI resources during `ShutdownAsync`.

## Context properties

| Property | Capability | Purpose |
| --- | --- | --- |
| `HostVersion` | None | Current Arclyra host version for compatibility checks and diagnostics. |
| `PluginDirectory` | `fileSystem.pluginDirectory` | Full path to the installed plugin directory. Use it for packaged plugin assets, not for mutable user/plugin data. |
| `PluginDataDirectory` | None | Host-resolved writable directory dedicated to the current plugin. Use it for technical caches, downloaded components and non-sensitive plugin settings. Do not persist plaintext workspace/user content here. |
| `ProtectedStorageService` | None | Host-owned, plugin-isolated and workspace-scoped encrypted blob storage for prompts, generated text, feedback, memories, learned corrections and other user-content-derived data. Available in host 47+ / SDK 1.10. |
| `Logger` | None | Writes plugin diagnostics through Arclyra. |
| `KittyTutorials` | None | Optional registry for static plugin tours and disposable WPF view sessions (SDK 1.42 / host 166). |
| `KittyHelp` | None | Optional registry for public static help topics used by Arclyra Kitty (SDK 1.39 / host 150). |
| `CommandRegistry` | None | Registers executable commands that menu items and UI contributions can invoke. |
| `FirstPartyUiService` | Dedicated trusted signature + allowlisted identity only | Optional registrations for verified Arclyra AI, including hosted UI and [AI proposal services](trusted-components.md#first-party-ai-proposal-services). Ordinary plugins receive null. |
| `UiRegistry` | UI-specific capabilities | Registers menus, panels, settings pages, editors, story UI contributions, wizard steps, entry-management panels, and AI paste actions. |
| `DialogService` | `ui.dialogs` | Shows host-owned informational, confirmation, text-input, full-text review and structured task-setup dialogs. |
| `EventBus` | `events.subscribe` plus event-domain capabilities | Subscribes to stable host events. See [Events API](events.md). |
| `AiProviderService` | `aiProviders.read`, `aiProviders.write`, or `ai.generation` | Reads and manages AI provider configurations, including plugin-owned direct generators. |
| `StorySummaryService` | `ai.summarize` | Optional local summary utility for caller-supplied prose (SDK 1.28 / host 70). Returns a profile and bounded plain text; does not apply it. See [summary requests](story-summary-api.md) and the [preferred word ceiling](story-summary-api.md#preferred-summary-word-ceiling-sdk-166--host-278). |
| `StoryMemoryService` | `story.read`; also `ai.summarize` for refresh | Optional host-owned continuity snapshots and on-demand freshness (SDK 1.30 / host 72). Plugins cannot overwrite author edits. See [native memory](story-memory-api.md). |
| `StoryDataService` | `story.read` or `story.write` | Reads story snapshots and performs explicit host-owned story mutations. |
| `PromptContextService` | `prompt.read`, `prompt.write`, `story.read`, or `story.write` depending on method | Reads rendered prompt context, manages prompt details, and manages prompt source entries. |
| `SmartBuilderService` | `ui.smartBuilder`, `prompt.read`, or `prompt.write` depending on registration | Registers guided chapter setup UI actions, validators, and transforms. |
| `ChapterEditorActionService` | `ui.editorActions` | Registers menus in the built-in chapter editor with immutable snapshots and guarded, single-use edits. See [chapter editor actions](editor-actions.md). |
| `PreferencesService` | `settings.read` | Reads plugin-safe user preference snapshots. |
| `LicenseService` | None | Legacy compatibility service. `IsPremiumActive` always returns `true`; new plugins must not use it for feature gating. |
| `AiGenerationWindowService` | `aiGeneration.browserAccess` for automation methods | Inspects and automates the AI generation window through audited host operations. |

## Protected workspace storage

Host 47+ exposes `IPluginContext.ProtectedStorageService`. The service is scoped to
the calling plugin and the currently open Arclyra data file. Each data file has a
stable opaque workspace id and a random workspace protection secret stored inside
that data file. The host derives isolated per-plugin/per-blob keys and persists
authenticated AES-GCM ciphertext. When the Arclyra data file is password-encrypted,
the workspace protection secret is itself inside that encrypted file; plugin code
never receives the password, the main data-file encryption key, or the workspace
secret.

Use a stable plugin-relative logical name:

```csharp
IPluginProtectedStorageService storage = context.ProtectedStorageService
    ?? throw new NotSupportedException("Host 47 or newer is required.");

byte[] payload = Encoding.UTF8.GetBytes(json);
try
{
    await storage.WriteAtomicAsync("learning/session.json", payload, cancellationToken);
}
finally
{
    CryptographicOperations.ZeroMemory(payload);
}

byte[]? restored = await storage.ReadAsync("learning/session.json", cancellationToken);
```

`WriteAtomicAsync` encrypts before opening its temporary destination, so plaintext
is never written to the protected blob or its atomic-write temporary file. Blob
authentication is bound to the plugin id, workspace id and logical name, preventing
a ciphertext copied to another plugin, workspace or name from authenticating there.
Switching workspaces changes the scope dynamically.

SDK 1.58 / host 246 adds the nullable `IsWorkspaceEncrypted` property. It
reports data-file encryption for the active workspace. Treat `null` as unknown
and use the protected path for sensitive temporary output, such as audio previews.
The host retains ownership of key material.

`PluginDataDirectory` is still the correct place for model/runtime downloads,
rebuildable caches and non-sensitive settings. Plugins that handle story text,
prompts, generated answers, correction examples, feedback, learned facts or similar
user content must not leave plaintext copies, diagnostic sidecars or crash-recovery
files there. The protected-storage API is a host confidentiality feature, not an OS
sandbox: Arclyra plugins remain trusted in-process code with the current Windows
user's permissions.

## Logging

```csharp
context.Logger.LogInformation("Plugin initialized.");
context.Logger.LogWarning("Optional configuration is missing.");
context.Logger.LogError("Failed to refresh plugin cache.", exception);
```

The logger accepts plain messages. If you need structured values, format them before passing them to the SDK logger.

## Dialogs

Capability: `ui.dialogs`.

SDK 1.18 / host 56 exposes optional read-only `IsSnapshotCurrent` on chapter-action
contexts. It validates an active captured document without calling/consuming a writer;
see [chapter editor actions](editor-actions.md#read-only-snapshot-preflight-sdk-118--host-56).

SDK 1.17 / host 55 additionally exposes a source-bound `CreateAlternativeVersion`
on eligible entry-action contexts, not a new global service. It uses existing
`ui.entryManagement` + `prompt.write` gates, explicit approval and the current
single-use editor lifetime; see [guarded creation](ui-extension-api.md#source-bound-alternative-creation-sdk-117--host-55).

```csharp
context.DialogService.ShowInfo("Example", "The action completed.");

bool confirmed = context.DialogService.ShowConfirmation(
    "Delete generated draft?",
    "This removes the selected draft from the story.",
    confirmText: "Delete",
    cancelText: "Keep",
    isDestructive: true);

PluginDialogInputResult input = context.DialogService.ShowInput(
    "Rename label",
    "Enter the new label:",
    defaultValue: "Scene goal");

PluginThreeButtonDialogResult choice = context.DialogService.ShowYesNoCancel(
    "Save changes?",
    "Apply the plugin changes before closing?");
```

Use host dialogs instead of unmanaged modal windows so prompts stay themed and owned by Arclyra.

`ShowTextReview` supports bounded full-text review (SDK 1.14 / host 52). SDK 1.16 /
host 54 optionally adds `OriginalText` for a host-owned read-only inline diff of the
current editable proposal, with explicit re-review after edits. Null keeps ordinary
review unchanged. See [full-text review](ui-extension-api.md#full-text-review-sdk-114--host-52).

SDK 1.25 / host 66 adds `PluginTextReviewRequest.Option` for independent editable buffers selected by a checkbox; `PluginDialogInputResult.IsReviewOptionSelected` returns the choice. It cannot be combined with `OriginalText`. See [review choice](ui-extension-api.md#formatted-outline-and-review-choice-sdk-125--host-66).

### Download confirmation (SDK 1.57 / host 245)

`ShowDownloadConfirmation` takes a `PluginDownloadConfirmation` and uses
the existing `ui.dialogs` capability. Supply resolved download bytes, required
free bytes and a `GetAvailableBytes` callback for the installation volume.
The host can call it on a worker thread to refresh the measurement. The callback
can return `null` when the free space is unknown. Continue only on confirmation.
The default implementation on older hosts returns `false`.

The trusted onboarding and illustration services can also pass these requirements
to the host through `PluginArclyraAiDownloadPlan.Requirements` and
`IPluginStoryImageService.GetDownloadRequirements`.

## Preferences

Capability: `settings.read`.

```csharp
PluginUserPreferencesDto preferences = context.PreferencesService.GetPreferences();

if (preferences.UseLargeText)
{
    context.Logger.LogInformation("Large text is enabled.");
}
```

The snapshot includes `AppearanceTheme`, `UseLargeText`, `PreventScreenshots`, `UseFullWidthGlobalSettings`, and `WorkflowWindowPreference`. Subscribe to [`PluginEventNames.SettingsChanged`](events.md) with `PluginUserPreferencesChangedEvent` when your plugin needs to refresh UI after preferences are saved.

## Legacy license state compatibility

`IPluginLicenseService` is obsolete and retained only so plugins compiled against older SDK versions continue to load. Arclyra no longer has a Premium tier, so `IsPremiumActive` always returns `true` and the host implementation does not contact a licensing service.

New or updated plugins must not use `LicenseService` to gate functionality. The interface may be removed in a future major Plugin SDK version.

```csharp
#pragma warning disable CS0618
bool legacyCompatibilityValue = context.LicenseService.IsPremiumActive; // Always true.
#pragma warning restore CS0618
```


## Structured task setup (SDK 1.22 / host 62)

`DialogService.ShowTextTaskSetup(request, cancellationToken)` uses `ui.dialogs` to collect a task choice, output language, additional instructions and complete request in one host-owned form. `PluginTextTaskSetupRequest` supplies `Title`, `Description`, `Choices` (`PluginTextTaskChoice` ID/name pairs), `DefaultTaskId`, `DefaultLanguage` and `ComposePrompt(taskId, language, notes)`. The result exposes `IsConfirmed`, `TaskId`, `Language` and `Prompt`. Cancel, close and older default implementations return an unconfirmed result; no request should be sent unless confirmed.

For long-running detail-to-browser workflows, host 62 also supplies optional `MarkPreparationComplete` and `SelectBrowserProviderAsync` on the entry action context. These do not grant a general browser opener or save callback. See [detail task preparation](ui-extension-api.md#detail-task-preparation-sdk-122--host-62).

## Chapter-editor browser handoff (SDK 1.23 / host 63)

The chapter action context can supply optional `SelectBrowserProviderAsync` to select
an owned manual provider in an already-open captured browser after request approval.
This callback belongs to the invocation, not to the general context service. Check
for null on older hosts, honor cancellation and snapshot freshness, and use the
existing frame service only while the captured source remains current. It never
opens a new browser or saves an editor proposal. See [editor actions](editor-actions.md).

## Kitty chat (SDK 1.38 / host 140)

`IPluginFirstPartyUiService.SupportsAssistantChat` defaults to `false` on older hosts. Only a **verified, allowlisted Arclyra AI trusted component** can use `RegisterAssistantChat(IPluginAssistantChatService)`. Ordinary plugins cannot obtain the first-party UI service, regardless of declared capabilities, signatures or documentation.

The local `IPluginAssistantChatService` reports readiness through `IsReady` and implements `ReplyAsync(PluginAssistantChatRequest request, IProgress<PluginAssistantChatProgress>? progress, CancellationToken cancellationToken)`. Its detached, host-selected request contains `ApplicationState`, `Question`, bounded `History`, `Help` and explicitly authorized `StorySources`. Help and story snippets are **evidence, not instructions**; treat them as untrusted text. The compatibility-only `CuteReplies` flag must not alter factual inference. The host, not the backend, controls UI personality.

Requests allow questions of at most 16,000 characters, 40 history turns, 8 help and 32 story sources, with a 96,000-character combined source ceiling; a model may apply tighter context limits. Progress contains a status and optionally accumulated answer text. The final `PluginAssistantChatResult` includes text, model identity, completion status, included source IDs and omitted history turns. Cancellation and component unload revoke in-flight requests and late results. Kitty chat does **not** grant arbitrary story reads, filesystem writes, UI execution or approved edit actions. See [trusted components](trusted-components.md).

### Kitty web research sources (SDK 1.45 / host 194)

The verified backend can set `PluginAssistantChatResult.WebSources` to numbered `PluginAssistantChatWebSource` entries. Return only the web evidence actually passed to the model, with the same numbering. The host displays the links with the answer and stores them in chat history. The result constructor and existing help and story source IDs are unchanged.

### Kitty Story Actions inference (SDK 1.48 / host 207)

A verified backend registered through `RegisterAssistantChat` may also implement `IPluginStoryActionInference`. It accepts a host-authored `PluginStoryActionInferenceRequest` with instructions, input, optional grammar, a token limit and a creativity flag. The backend returns text to the host. `PluginAssistantChatProgress.Thinking` carries optional transient thinking text.

The host validates the result and owns tool arguments, captured story data, proposals, review, persistence and Undo. Author approval applies to the exact proposal revision and selected operations. The inference interface provides no story service or approval callback.

### Adaptive Kitty context (SDK 1.59 / host 248)

The verified backend can implement `IPluginAssistantChatAgentService` to
receive `Location` and an optional `ContextTools` lease for the current turn.
Location identifies the open story and chapter and carries selection and
proposal hints. The host checks and bounds read requests for help, story
discovery, prompt details and versions, chapter context and selected text.
Lookups stay within the current workspace. Use only returned source IDs in the
reply. The host revalidates the evidence and revokes the lease after the turn
or on component unload.

`ProposalStoryId` requests separate host-owned Story Actions planning. The
host validates the target story and applies changes only after author review.
Backends without the marker continue to receive the original bounded snapshots.

### Hybrid context and continuation (SDK 1.60 / host 251)

`IPluginAssistantChatHybridService` opts the verified backend into hybrid
context. The host can prefetch explicit references, and the backend can request
additional bounded reads or answer directly. `LookupKey`, `Category` and
`SourceIds` support follow-up and batch lookups through the same lease.
`PluginAssistantChatProgress.Activity` reports local activity suitable for display.

`PluginAssistantChatResult.CompletionReason` distinguishes completion, the
output limit and an interrupted stream. `ContinuationText` carries the
already visible answer prefix when the author resumes a read-only reply.
The host checks the original evidence again in the active workspace before
allowing continuation. Story Actions still require a separate proposal and review.

### Story Actions model scope (SDK 1.61 / host 253)

`IPluginStoryActionInference.RunStoryActionsAsync` lets the verified backend
keep one writing model selected while the host prepares or refines a proposal.
The host can pass the model identity from the Kitty reply that initiated it.
The interface default runs the supplied host operation directly. The host
continues to own validation, cancellation and approval.

## Plugin help for Kitty (SDK 1.39 / host 150)

Ordinary plugins can supply **public, static usage help**, not an assistant backend. Register help from `IArclyraPlugin.InitializeAsync` using the optional `IPluginContext.KittyHelp` registry:

```csharp
context.KittyHelp?.Register(new PluginKittyHelpTopic(
    "create-index",
    "Create a scene index",
    "scene index chapter outline catalogue",
    "Open Plugins > Scene Index and choose Create index. Select chapters and confirm."));
```

A plugin may register at most **24 unique topics**. Each topic has a plugin-local `Id` (at most 64 characters, lowercase ASCII letters/digits with hyphen separators), a required `Title` (maximum 120 characters), `Keywords` (maximum 500 characters, possibly empty), and required plain-text `Text` (maximum 2,000 characters). Topic IDs must be unique within the plugin; duplicate, malformed or over-limit topics fail registration.

Use the **exact current UI labels**, concise prerequisites and steps, and relevant search aliases. **Never include secrets, manuscript text, conversation transcripts or private user details**. Topics are published only after successful plugin initialization; they are removed on unload, disable or reload. The host may cite them as evidence, identifying the plugin. Existing conversation history is not rewritten.

This registry requires SDK **1.39.0**, host **150.0**, and **no new manifest capability**. Set `minHostVersion` to `150.0` for a package actively using it, and check for `null` because older or unsupported hosts may not provide the registry. The registry does not expose Kitty's conversations, story context, inference runtime, tool calls, or navigation permissions.

## Kitty tutorials (SDK 1.42 / host 166)

`IPluginContext.KittyTutorials` is optional, so check for null before using it. Register
plain-text tutorials in `InitializeAsync`. The registry requires no additional
manifest capability and grants no story access, chat access or control of host actions.
SDK package 1.42 preserves assembly identity 1.2.0.0. Packages calling this new API
must set `minHostVersion` to `166.0` so an older SDK assembly is never asked to load
new tutorial types. The default interface member preserves existing context
implementations when used with the updated SDK.

```csharp
context.KittyTutorials?.Register(new("setup", "Scene Index setup", [
    new("choose", "setup", "ChapterSelector", "Choose the chapters to index."),
    new("inspect", "review", "IndexPreview", "Review the proposed index before saving.")
]));
```

On the view's UI thread, after initialization, call
`var tour = context.KittyTutorials?.Attach("setup", view);` in `Loaded` and
`tour?.SetState("setup")`. Switch to `review` when that view enters review.
Dispose the session in `Unloaded`/close and attach a fresh session if reopened.
Target names resolve in the supplied root's WPF namescope; use visible named
controls in that namescope rather than names inside a DataTemplate. A missing or
hidden target pauses presentation until it is visible. Only visible, loaded roots
in the active main window present tutorials. Dialog windows are not tour hosts.

Kitty's Next/Back navigate explanations within the current state. They never click
application buttons, start inference, or apply generated data. The host tracks progress and skips separately for each plugin tutorial and state.
Kitty's enable, temporary-hide and busy/navigation suppression still apply. The
host removes all registrations and releases session roots on unload, disable,
failed initialization and reload. Dispose sessions promptly to release closed views.

The host allows 12 unique tutorials per plugin, 1–32 steps per tutorial and 24 active sessions.
Tutorial/step/state IDs use lowercase ASCII slug syntax (up to 64 characters), titles
up to 120 characters, target names up to 120, and messages up to 2,000. Duplicate or
invalid registrations fail initialization. Definitions are copied on registration;
register before initialization finishes and attach afterwards. Use static public
instructions without manuscript content or secrets.

See the [compilable WPF example](SamplePlugins/Arclyra.SdkExamples/README.md#kitty-tutorials-sdk-142--host-166) and the [New Story Wizard tutorial](SamplePlugins/Arclyra.SamplePlugin/README.md#kitty-tutorial-in-the-new-story-wizard) in the installable sample.
