# SDK compatibility and migration

**SDK 1.66.0** is the SDK version used by Arclyra Writing Studio **master** build **286**. Choose `minHostVersion` for the newest SDK feature your plugin uses. [ArclyraWritingStudio master, build 286 (`1c3b854`)](https://github.com/jdswcz/ArclyraWritingStudio/commit/1c3b8544338ea22724897395ee65e02b0a3eb7af)

The SDK contracts and packaging targets follow the source commit. The NuGet README and sample projects use this repository's standalone layout. The template requires host **78.0**. SamplePlugin and the opt-in Kitty tutorial recipe require host **166.0**.

## Additive milestones

| SDK | Minimum host where documented | Addition |
| --- | --- | --- |
| 1.1 | 38 | Host-owned persistent story conversation transactions. |
| 1.2 | 39 | Separate transient thinking trace. |
| 1.3 | 40 | Writable plugin data directory. |
| 1.4 | 41 | Smart Builder completed-draft actions. |
| 1.5 | 42 | Prompt-detail editor actions; host 48 also presents them for alternative Versions. |
| 1.7 | 43 | `CurrentDraftContent` for saved working manuscript text. |
| 1.8 | 45 | Request-local generation menu choices, including chapter-context overrides. |
| 1.9 | 46 | Cancellable draft actions and guarded revision application. |
| 1.10 | 47 | Plugin-isolated, workspace-scoped encrypted storage. |
| 1.11 | 49 | Transient generation-stage user actions. |
| 1.12 | 50 | Reserved first-party UI placement; unavailable to ordinary plugins. |
| 1.13 | 51 | Ordinary owned-provider toolbar replacement and manual browser workflow. |
| 1.14 | 52 | Approved direct-frame scripts, full-text review and reviewed draft import. |
| 1.15 | 53 | Prompt-detail cancellation, freshness preflight and alternative-version indication. |
| 1.16 | 54 | Host-owned inline diff with explicit review after each proposal edit. |
| 1.17 | 55 | Single-use, source-bound creation of an unused alternative version. |
| 1.18 | 56 | Read-only chapter-editor snapshot freshness check. |
| 1.19 | 57 | Explicitly armed host-owned browser live preview. |
| 1.20 | 59 | Chapter-sized preview and reviewed lossless split import. |
| 1.21 | 60 | Stored-chapter mapping and reviewed, conflict-aware outgoing chapter synchronization. |
| 1.21, unchanged signatures | 61 | Owner-bound prompt-detail browser invocation against the already-visible manual provider. |
| 1.22 | 62 | One task/language/notes/request dialog, preparation-complete callback and captured owned-provider selection. |
| 1.23 | 63 | Automatic owned-browser observation, compact contextual toolbars, reviewed full-story loading, incremental preview envelopes and chapter-editor browser selection. |
| 1.24 | 65 | Raw chapter outline/number, rendered prompt without outline, explicit draft boundaries and guarded browser draft discard. |
| 1.25 | 66 | Template-rendered outline and optional review checkbox with independent edited buffers. |
| 1.26 | 67 | Captured story/chapter/manuscript identities, source validation and observation rebasing. |
| 1.27 | 68 | Captured manuscript including unsaved staging, known browser boundaries and reviewed compact context. Host 69 fixes selected-chapter eligibility without changing signatures. |
| 1.28 | 70 | Capability-gated local summary requests (`ai.summarize`) and cancellable toolbar progress. |
| 1.29 | 71 | Selection-or-document editor replacement with guarded one-step Undo and manual saving. |
| 1.30 | 72 | Optional native continuity memory reads and on-demand freshness. |
| 1.31 | 77 | Explicit host-owned active browser automation leases, acknowledged staging and dynamic Start/Stop toolbar controls. |
| 1.32 | 86 | Optional `IPluginStorySummaryProgress`: typed transient cumulative previews and source-character progress. |
| 1.33 | 92 | Opt-in source-bound direct generation lease and unapproved interrupted-preview exception; host 93 adds explicit keep/restart choices. |
| 1.34 | 102 | Trusted-only read-only prompt-review contracts; host 104 optionally streams validated cumulative suggestion snapshots. |
| 1.35 | 115 | Optional `PluginChapterDto.CurrentDraftId` identifies the saved structured working/displayed revision supplying `CurrentDraftContent`; null for legacy-only text. |
| 1.36 | 134 | Verified-first-party `IPluginArclyraAiOnboarding` provides first-launch readiness, download approval, progress and cancellation. The current component can select the recommended model by hardware under the existing method name. |
| 1.37 | 136 | Introduced `PluginArclyraAiSetupStage.RefusalRepair`. The current onboarding contract retains this historical enum value for compatibility. |
| 1.38 | 140 | Verified-first-party local Kitty assistant backend: `IPluginAssistantChatService`, bounded sources/history, streaming status and revocable registration. |
| 1.39 | 150 | Ordinary plugins register up to 24 public, static `PluginKittyHelpTopic` records via optional `IPluginContext.KittyHelp`, without exposing chat or user data. |
| 1.40 | 159 | Trusted `IPluginStoryCreationService` for temporary story proposals. |
| 1.41 | 162 | `PluginStoryCreationResult.Warnings` for recoverable omissions and compatibility notices. |
| 1.42 | 166 | Optional `IPluginContext.KittyTutorials` for static WPF tours from ordinary plugins. |
| 1.43 | 167 | Trusted `IPluginChapterOutlineService` for reviewed Markdown plans and alternative directions. |
| 1.44 | 178 | Trusted `IPluginPromptDetailDraftService` for a single author-reviewed prompt detail proposal. |
| 1.45 | 194 | [Kitty web sources](host-services-api.md#kitty-web-research-sources-sdk-145--host-194) on replies from the verified backend. |
| 1.46 | 195 | Trusted [Prompt Detail Studio](ui-extension-api.md#prompt-detail-studio-sdk-146--host-195) registration and optional entry-action target snapshots. |
| 1.47 | 206 | Studio output formatting and optional structure preservation. |
| 1.48 | 207 | Optional [Kitty Story Actions inference](host-services-api.md#kitty-story-actions-inference-sdk-148--host-207) on the verified chat backend, plus transient thinking progress. |
| 1.49 | 209 | Optional plain-text and numbered-scene [chapter outline formats](ui-extension-api.md#chapter-outline-generation-sdk-143--host-167). |
| 1.50 | 220 | Nullable Studio thinking override fields. Host 223+ with the current Arclyra AI follows its global native-thinking preference. |
| 1.51 | 229 | Trusted [chapter improvement](ui-extension-api.md#chapter-improvement-sdk-151--host-229) proposals and optional direct-generation `ChapterOutline` / `ActivityStatus` properties. |
| 1.52 | 233 | Optional `IPluginArclyraAiModelOnboarding` for model and quality selection during first launch. |
| 1.53 | 234 | Trusted [story illustration service](ui-extension-api.md#local-story-illustrations-sdk-153--host-234) and host-owned image gallery. |
| 1.54 | 237 | [Structured plain text](ui-extension-api.md#structured-plain-text-sdk-154155--host-237241) output in Prompt Detail Studio. |
| 1.55 | 241 | Optional Studio `ProposalNotice` for usable proposals with incomplete content or formatting. |
| 1.56 | 243 | Trusted [story audio studio](ui-extension-api.md#local-story-audio-sdk-156--host-243) for chapter narration and audiobook export. |
| 1.57 | 245 | [Download confirmation dialog](host-services-api.md#download-confirmation-sdk-157--host-245), optional image and onboarding download requirements, and a trusted character voice editor. |
| 1.58 | 246 | Optional `IPluginProtectedStorageService.IsWorkspaceEncrypted` reports data-file encryption status. |
| 1.59 | 248 | Optional [Kitty context tools](host-services-api.md#adaptive-kitty-context-sdk-159--host-248) and requests for host-owned Story Actions planning. |
| 1.60 | 251 | Optional hybrid Kitty context, activity status, completion reasons and read-only reply continuation. |
| 1.61 | 253 | `RunStoryActionsAsync` keeps a verified backend's model selection across one Story Actions workflow. |
| 1.62 | 255 | Optional audio direction snapshots and host-mediated `SaveDirectionsAsync`. |
| 1.63 | 256 | Optional `PluginStoryAudioDirection.SpokenText` stores author-approved synthesis wording for a passage. |
| 1.64 | 265 | Optional [passage and word-level expression directions](story-data-api.md#story-audio-expression-directions-sdk-164--host-265) on `PluginStoryAudioDirection`. |
| 1.65 | 274 | Optional [measured current-stage progress](ai-generation-api.md#current-stage-progress-sdk-165--host-274) on `PluginAiGenerationProgress` and `PluginStorySummaryProgress`. |
| 1.66 | 278 | [Preferred summary word ceiling](story-summary-api.md#preferred-summary-word-ceiling-sdk-166--host-278) on `IPluginStorySummaryService`. Existing implementations default to 500. |

SDK 1.6 also adds built-in [chapter editor actions](editor-actions.md). Reusable [prompt-entry versions](prompt-entry-versions.md) and their assignments are part of the current baseline; older default interface implementations throw `NotSupportedException`. Host 58 groups prompt-detail registrations into **AI tools** and supplies an owned-toolbar return action without changing SDK signatures.

The current SDK assembly identity is `1.2.0.0`, while its package version is `1.66.0` and its file version is `1.66.0.0`. Do not infer API support from assembly identity alone. Additive init properties preserve earlier positional constructors; they can be null when a context on the current SDK does not supply an optional service. Default interface members preserve older implementations on the current SDK; they cannot add missing members to an older installed SDK binary. New consumers need the documented minimum host as well as missing-service/callback checks. Do not use a null check as a substitute for minimum-host validation.

## Migration choices

- **Saved prose:** read `PluginChapterDto.CurrentDraftContent` from a fresh story snapshot. On host 115+ use `CurrentDraftId` to identify the structured working/displayed revision; a null ID can still accompany nonempty legacy prose. A stable ID alone does **not** prove unchanged text, and unsaved editor content is excluded. `Content` is the chapter outline; old generated-answer caches and alternative revisions are not authoritative manuscript text.
- **Prompt versions:** prefer reusable version APIs over the obsolete per-chapter customization adapters. Main is virtual and read-only through version APIs. Inspect usage before deletion and preserve the distinction between source IDs and story prompt-detail IDs.
- **Delayed UI actions:** use the supplied cancellation and freshness callbacks, then use the single-use apply callback only after approval. A preflight is not a lease; apply revalidates independently. Release retained callbacks on completion/unload.
- **Sensitive data:** persist prompts, generated answers, feedback and learned data through protected workspace storage. Use the writable data directory for model/runtime downloads and non-sensitive settings. Do not log creative content or secrets.
- **Browser integrations:** declare `ui.aiGenerationToolbar`, `prompt.read` and `aiGeneration.browserAccess` only as needed. Register an owned manual provider, retain **Other providers**, and use approved-frame operations. Preview polling never means generation completed and never saves revisions. Require host 61 for prompt-detail-origin browser handoff, or host 62 for the structured task form, preparation completion and approved provider selection in the captured window. Host 63 is required for automatic observation preparation, loaded-story boundaries, incremental polling and chapter-editor browser selection. Optional callbacks may be null; detect support before invoking them.
- **Summary consumers:** distinguish caller-supplied [summary proposals](story-summary-api.md) (host 70) from persisted [native memory](story-memory-api.md) (host 72). Check memory status, preserve author edits, and generate only on demand. `ai.summarize` grants no general manuscript writer or summary-provider registration.
- **Active browser workflows:** require host 77, acquire `BeginAutomation` only in an explicit owned toolbar action and return immediately. Own the session/task until completion, observe its cancellation and dispose it; acknowledge each complete current-chapter preview before another DOM cycle. Passive observers cannot initiate active generation.
- **Editor tools:** host 71 adds `ReplaceSelectionOrDocument`; zero selection means whole document, while whitespace-only selection never escalates. Keep explicit proposal review and handle every apply status.
- **Typed summary progress:** host 86 and SDK 1.32 add cumulative provisional preview status, not a trustworthy completed summary. A successful final response remains authoritative.
- **Measured progress:** require SDK 1.65 and host 274 to use `StageProgress`. Set the percentage only when it can be measured for the current stage. Existing status-only consumers continue working.
- **Default summary length:** require SDK 1.66 and host 278 to read `PreferredMaximumWords`. Use it to initialize the budget and submit the selected `MaximumWords` explicitly.
- **Source-bound generation:** host 92 + SDK 1.33 supply a cheap invalidation predicate and token; interrupted previews must remain unapproved and uncommitted. Host 93 requires an explicit keep/restart decision.
- **Local prompt review:** SDK 1.34 / host 102 enables the trusted-only `IPluginPromptReviewService`, with strictly scoped editable targets and host-owned approval. Host 104 can report fully validated cumulative results through a dual-interface progress object. Ordinary plugins cannot register it.
- **Kitty help:** ordinary plugins can register static public help topics (SDK 1.39 / host 150). Register on initialization and let the host revoke topics on unload. Never include manuscript text, secrets, or dynamic user context in public topics; no additional manifest capability is required.
- **Kitty tutorials:** require SDK 1.42 and host 166. Register static guidance during initialization and attach on the WPF view thread once the view loads. Dispose the session when the view unloads. See [Kitty tutorials](host-services-api.md#kitty-tutorials-sdk-142--host-166).
- **Trusted AI proposals:** use the host minima above for story creation, warnings, chapter outlines and prompt-detail drafting. Older installed SDKs lack the new contracts. The verified component also checks the feature flag before registering. See [first-party proposal services](trusted-components.md#first-party-ai-proposal-services).
- **Studio and chapter generation:** check the Studio service's output formatting option and the outline service's format support before selecting their newer formats. Keep `ChapterOutline` optional when using SDK 1.51 and treat `ActivityStatus` as editor display text. See [chapter generation metadata](ai-generation-api.md#chapter-outline-and-editor-activity-sdk-151--host-229).
- **Trusted Kitty chat and onboarding:** host 134–140 enables setup and local assistant registration only on the existing verified Arclyra AI first-party path; an ordinary plugin signature or manifest cannot opt in. Review [trusted components](trusted-components.md) and [host services](host-services-api.md).
- **Distribution:** ordinary developer signing does not grant Trusted Component authority. Ordinary plugins must use their own IDs and omit reserved trusted profiles and first-party placement.

## Verification

Build a plugin against the matching SDK, install it in the minimum supported host, and exercise cancel, stale editors, workspace/provider changes, unload and normal save/import. New browser APIs also require real Windows/CefSharp qualification. Source inspection and synthetic tests do not qualify live website behavior or hardware performance.
