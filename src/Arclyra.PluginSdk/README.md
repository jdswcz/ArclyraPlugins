# Arclyra Plugin SDK

**SDK 1.66.0** provides .NET 8 Windows/WPF contracts, DTOs, helpers and MSBuild packaging targets. Assembly identity remains **1.2.0.0**, and file version is **1.66.0.0**.

The SDK sources and packaging helpers match the public contracts of Arclyra Writing Studio **master** build **286**. [ArclyraWritingStudio master, build 286 (`1c3b854`)](https://github.com/jdswcz/ArclyraWritingStudio/commit/1c3b8544338ea22724897395ee65e02b0a3eb7af)

| SDK | Minimum host | New contracts |
| --- | --- | --- |
| 1.32 | 86 | `IPluginStorySummaryProgress`, `PluginStorySummaryProgress`: optional transient local summary preview and completed-source counts. |
| 1.33 | 92 | `RequireCurrentSourceSnapshot`, request validity predicate and cancellation, `PluginAiGenerationIncompleteException` for unapproved interrupted previews. Host 93 adds reviewed restart decisions. |
| 1.34 | 102 | `IPluginPromptReviewService` and related request/target/suggestion/result contracts, registered only via trusted `FirstPartyUiService`. Host 104 adds optional cumulative validated result progress. |
| 1.35 | 115 | `PluginChapterDto.CurrentDraftId` identifies the saved structured revision behind `CurrentDraftContent`; null for legacy-only text. |
| 1.36 | 134 | `IPluginArclyraAiOnboarding` first-launch setup for the verified component. The component chooses the model. |
| 1.37 | 136 | Introduced the historical `RefusalRepair` setup stage. The enum value remains available for compatibility. |
| 1.38 | 140 | `IPluginAssistantChatService` local read-only Kitty chat, verified first party only. |
| 1.39 | 150 | `IPluginContext.KittyHelp` for public static plugin usage topics; available to ordinary plugins. |
| 1.40 | 159 | Trusted `IPluginStoryCreationService` for temporary story proposals. |
| 1.41 | 162 | `PluginStoryCreationResult.Warnings` for recoverable omissions and compatibility notices. |
| 1.42 | 166 | Optional `IPluginContext.KittyTutorials` for static WPF tours from ordinary plugins. |
| 1.43 | 167 | Trusted `IPluginChapterOutlineService` for reviewed Markdown plans and alternative directions. |
| 1.44 | 178 | Trusted `IPluginPromptDetailDraftService` for a single author-reviewed prompt detail proposal. |
| 1.45 | 194 | Numbered web sources on verified Kitty replies. |
| 1.46 | 195 | Trusted Prompt Detail Studio registration and optional editor target snapshots. |
| 1.47 | 206 | Studio Markdown or plain-text output and optional structure preservation. |
| 1.48 | 207 | Optional Kitty Story Actions inference on the verified backend and transient thinking progress. |
| 1.49 | 209 | Optional plain-text and numbered-scene outline formats. |
| 1.50 | 220 | Studio thinking override fields retained for binary compatibility. Current Arclyra AI uses the global native-thinking preference. |
| 1.51 | 229 | Trusted chapter improvement proposals and optional outline and activity metadata for direct generators. |
| 1.52 | 233 | Trusted first-launch model and quality picker. |
| 1.53 | 234 | Trusted story illustration backend with host-owned gallery and storage. |
| 1.54 | 237 | Structured plain text in Prompt Detail Studio. |
| 1.55 | 241 | Optional Studio review notice for incomplete content or formatting. |
| 1.56 | 243 | Trusted story audio studio for chapter narration and audiobook export. |
| 1.57 | 245 | Download review with live free-space checks and a trusted character voice editor. |
| 1.58 | 246 | Nullable workspace encryption status on protected storage. |
| 1.59 | 248 | Optional, per-turn context reads on the verified Kitty backend. |
| 1.60 | 251 | Optional hybrid Kitty context, activity status and read-only reply continuation. |
| 1.61 | 253 | A shared writing model scope for the host's Story Actions workflow. |
| 1.62 | 255 | Read and save audio directions through the trusted studio request. |
| 1.63 | 256 | Optional author-approved wording for audio synthesis. |
| 1.64 | 265 | Optional passage presets and word-level expression spans for the trusted audio studio. |
| 1.65 | 274 | Optional `PluginAiStageProgress` on direct chapter generation and summary progress. |
| 1.66 | 278 | `IPluginStorySummaryService.PreferredMaximumWords` supplies the preferred initial summary word ceiling. |

See [developer guide](https://github.com/jdswcz/ArclyraPlugins/blob/master/README.md), [compatibility matrix](https://github.com/jdswcz/ArclyraPlugins/blob/master/sdk-compatibility.md), [Kitty help, tutorials and host services](https://github.com/jdswcz/ArclyraPlugins/blob/master/host-services-api.md), [story data](https://github.com/jdswcz/ArclyraPlugins/blob/master/story-data-api.md), [local summaries](https://github.com/jdswcz/ArclyraPlugins/blob/master/story-summary-api.md), [AI generation](https://github.com/jdswcz/ArclyraPlugins/blob/master/ai-generation-api.md) and [Smart Builder / prompt review](https://github.com/jdswcz/ArclyraPlugins/blob/master/smart-builder-api.md).

The host supplies `Arclyra.PluginSdk.dll`: **never package a second copy**. Default interface members do not introduce missing APIs into older host SDK binaries. Check the matching host version, availability, cancellation and source freshness. Packaging helpers are included; local packing does not publish to NuGet.
