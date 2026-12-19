# Ordinary plugins and Trusted Components

Ordinary plugins use the `.arcplugin` format, capability declarations and developer
signing described in [Packaging](packaging.md) and [Plugin signing tool](signtool.md).

The host reserves certain identities and signing profiles for first-party Trusted
Components. A `trustedComponent` manifest declaration does not grant authority:
the host requires an allowlisted identity/profile, a pinned release key and dedicated
integrity verification. An ordinary developer signature or user approval cannot
satisfy these checks. Ordinary plugins must omit this field and use their own IDs.

SDK 1.12 / host 50 adds optional `IPluginContext.FirstPartyUiService` for reserved
first-party placement. Ordinary plugins receive null and should use the standard
UI registrations for settings, panels, editor actions and owned browser toolbars;
see [UI extension API](ui-extension-api.md). No capability declaration grants access
to this service, and trusted status does not grant unrestricted host-service access.

All plugins remain in-process .NET code with the current user's privileges. Neither
capabilities nor signature classification provide an operating-system sandbox.
Signature verification establishes package identity and integrity, not correctness
of arbitrary plugin code.

## Read-only prompt reviewer registration (SDK 1.34 / host 102)

Only the verified allowlisted first-party component receives the optional `IPluginFirstPartyUiService.RegisterPromptReviewer(IPluginPromptReviewService)` registration. It permits local, read-only prompt-review recommendations, never direct modification or implicit approval. `IsReady` allows the host to offer setup. Host 104 optionally accepts validated cumulative result progress. Registration and outstanding work are revoked on component unload; older hosts reject the optional registration method.

Ordinary plugins cannot unlock this service through capability declarations, an ordinary developer signature or self-declared trusted status. See [local prompt review contracts](smart-builder-api.md#local-prompt-review-sdk-134--host-102).

## First-launch AI onboarding (SDK 1.36/1.37 / host 134/136)

The host accepts `IPluginArclyraAiOnboarding` **only** from an already loaded, signature-verified Arclyra AI Trusted Component; ordinary plugins cannot register this interface or acquire trust by naming it. `IsReadyForOnboarding` reports whether the local model, runtime and refusal repair are ready. `InstallCompactForOnboardingAsync(confirm, progress, cancellationToken)` keeps its historical name for binary compatibility. Current Arclyra AI reuses a ready installation or, with **Auto (recommended)** selected, uses installed RAM, CPU and compatible GPU resources to select and prepare a model without benchmarking. An existing Legacy setup can reuse its installed model or prepare Legacy Compact. The callback approves the selected model’s downloads and disk requirements. Cancellation retains resumable partial downloads; callers must handle cancellation and setup errors.

`PluginArclyraAiDownloadPlan` reports model name, remaining download bytes and disk requirements. `PluginArclyraAiSetupProgress` reports message, optional completion fraction, stage, ready state and optional byte counters. SDK 1.37 / host 136 includes `PluginArclyraAiSetupStage.RefusalRepair`. The first-run setup prepares the selected runtime and refusal-repair components before marking setup ready. A model change or Legacy performance evaluation in the Arclyra AI settings is a separate workflow.

SDK 1.52 / host 233 adds `IPluginArclyraAiModelOnboarding`. The host invokes
the picker factory on its UI dispatcher. The component resolves the selected
model and quality before asking for download approval, and can request separate
confirmation for Creative. Components implementing the base onboarding
interface can continue to use its original setup flow.

## Arclyra AI component updates

The host checks for a newer verified Arclyra AI package in the background at startup. The running host installs and activates a compatible update, shutting down the previous component and canceling its active work. Plugin-owned UI and registrations are released during unload. The host retains the previous package until activation succeeds and reloads it if activation fails. Models and local settings are retained. The host can recover an interrupted replacement at startup.

This is the host lifecycle for the verified Arclyra AI component. Plugin authors should observe cancellation and release registrations, views and ongoing tasks in their normal shutdown implementation.

## Kitty assistant registration (SDK 1.38 / host 140)

The same first-party verification gate controls `IPluginFirstPartyUiService.SupportsAssistantChat` and `RegisterAssistantChat(IPluginAssistantChatService)`. Older hosts return `false` or throw `NotSupportedException`. The single local chat backend receives only bounded host-approved evidence and is canceled/revoked when the verified component unloads. The API is read-only and grants no plugin-wide story, file or UI-write permissions.

Public plugin help registration via `IPluginContext.KittyHelp` (SDK 1.39 / host 150) is a **separate ordinary-plugin API**. It grants no trusted component identity or access to chat contents. See [host services](host-services-api.md#plugin-help-for-kitty-sdk-139--host-150).

The verified chat backend can attach [numbered web evidence](host-services-api.md#kitty-web-research-sources-sdk-145--host-194) from host 194 and optionally provide [Story Actions inference](host-services-api.md#kitty-story-actions-inference-sdk-148--host-207) from host 207. The host owns change proposals and validates the author's approval before applying a change.

## First-party AI proposal services

The verified Arclyra AI component can register one implementation of each service after checking the matching support property on `IPluginFirstPartyUiService`. Ordinary plugin manifests and developer signatures confer no access to these registrations. The host owns cancellation, review and any author-approved application.

| Feature | SDK | Minimum host | Support property and registration |
| --- | --- | --- | --- |
| [Story creation](ui-extension-api.md#ai-story-creation-sdk-140--host-159) | 1.40 | 159 | `SupportsStoryCreation` and `RegisterStoryCreator` |
| [Story creation warnings](ui-extension-api.md#story-creation-warnings-sdk-141--host-162) | 1.41 | 162 | `PluginStoryCreationResult.Warnings` on the existing story-creation service |
| [Chapter outline generation](ui-extension-api.md#chapter-outline-generation-sdk-143--host-167) | 1.43 | 167 | `SupportsChapterOutlineGeneration` and `RegisterChapterOutlineGenerator` |
| [Prompt-detail drafting](ui-extension-api.md#create-prompt-detail-sdk-144--host-178) | 1.44 | 178 | `SupportsPromptDetailDrafts` and `RegisterPromptDetailDrafter` |
| [Prompt Detail Studio](ui-extension-api.md#prompt-detail-studio-sdk-146--host-195) | 1.46 | 195 | `SupportsPromptDetailStudio` and `RegisterPromptDetailStudio`. SDK 1.47 / host 206 adds output formatting. |
| [Chapter outline formats](ui-extension-api.md#chapter-outline-generation-sdk-143--host-167) | 1.49 | 209 | `IPluginChapterOutlineService.SupportsOutputFormats` on the existing outline service. |
| [Chapter improvement](ui-extension-api.md#chapter-improvement-sdk-151--host-229) | 1.51 | 229 | `SupportsChapterImprovement` and `RegisterChapterImprover`. |

The default support properties return `false` and the default registration methods throw `NotSupportedException`. Set `minHostVersion` to the required host because an older installed SDK may lack the type definitions. [Kitty tutorials](host-services-api.md#kitty-tutorials-sdk-142--host-166) are also available to ordinary plugins through their separate registry.

## First-party story media

| Feature | SDK | Minimum host | Support property and registration |
| --- | --- | --- | --- |
| [Story illustrations](ui-extension-api.md#local-story-illustrations-sdk-153--host-234) | 1.53 | 234 | `SupportsStoryImages` and `RegisterStoryImageGenerator` |
| [Story audio](ui-extension-api.md#local-story-audio-sdk-156--host-243) | 1.56 | 243 | `SupportsStoryAudio` and `RegisterStoryAudioStudio` |

These registrations use the same verified first-party identity. The host owns
story selection and image storage. The audio studio receives captured manuscript
text for an explicit user action and can save approved audio directions through
the host callback supplied with that request.
