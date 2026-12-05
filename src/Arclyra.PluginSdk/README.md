# Arclyra Plugin SDK

**SDK 1.44.0** provides .NET 8 Windows/WPF contracts, DTOs, helpers and MSBuild packaging targets. Assembly identity remains **1.2.0.0**, and file version is **1.44.0.0**.

The SDK sources and packaging helpers match the public contracts of Arclyra Writing Studio **dev** build **193**. [ArclyraWritingStudio dev, build 193 (`5855c85`)](https://github.com/jdswcz/ArclyraWritingStudio/commit/5855c85e4f4959b06054c8c854f8d06b89a6dd2a)

| SDK | Minimum host | New contracts |
| --- | --- | --- |
| 1.32 | 86 | `IPluginStorySummaryProgress`, `PluginStorySummaryProgress`: optional transient local summary preview and completed-source counts. |
| 1.33 | 92 | `RequireCurrentSourceSnapshot`, request validity predicate and cancellation, `PluginAiGenerationIncompleteException` for unapproved interrupted previews. Host 93 adds reviewed restart decisions. |
| 1.34 | 102 | `IPluginPromptReviewService` and related request/target/suggestion/result contracts, registered only via trusted `FirstPartyUiService`. Host 104 adds optional cumulative validated result progress. |
| 1.35 | 115 | `PluginChapterDto.CurrentDraftId` identifies the saved structured revision behind `CurrentDraftContent`; null for legacy-only text. |
| 1.36 | 134 | `IPluginArclyraAiOnboarding` first-launch setup for the verified component. The component chooses the model. |
| 1.37 | 136 | Setup progress can report `RefusalRepair`; trusted install prepares CPU fallback and managed repair components. |
| 1.38 | 140 | `IPluginAssistantChatService` local read-only Kitty chat, verified first party only. |
| 1.39 | 150 | `IPluginContext.KittyHelp` for public static plugin usage topics; available to ordinary plugins. |
| 1.40 | 159 | Trusted `IPluginStoryCreationService` for temporary story proposals. |
| 1.41 | 162 | `PluginStoryCreationResult.Warnings` for recoverable omissions and compatibility notices. |
| 1.42 | 166 | Optional `IPluginContext.KittyTutorials` for static WPF tours from ordinary plugins. |
| 1.43 | 167 | Trusted `IPluginChapterOutlineService` for reviewed Markdown plans and alternative directions. |
| 1.44 | 178 | Trusted `IPluginPromptDetailDraftService` for a single author-reviewed prompt detail proposal. |

See [developer guide](https://github.com/jdswcz/ArclyraPlugins/blob/master/README.md), [compatibility matrix](https://github.com/jdswcz/ArclyraPlugins/blob/master/sdk-compatibility.md), [Kitty help, tutorials and host services](https://github.com/jdswcz/ArclyraPlugins/blob/master/host-services-api.md), [story data](https://github.com/jdswcz/ArclyraPlugins/blob/master/story-data-api.md), [local summaries](https://github.com/jdswcz/ArclyraPlugins/blob/master/story-summary-api.md), [AI generation](https://github.com/jdswcz/ArclyraPlugins/blob/master/ai-generation-api.md) and [Smart Builder / prompt review](https://github.com/jdswcz/ArclyraPlugins/blob/master/smart-builder-api.md).

The host supplies `Arclyra.PluginSdk.dll`: **never package a second copy**. Default interface members do not introduce missing APIs into older host SDK binaries. Check the matching host version, availability, cancellation and source freshness. Packaging helpers are included; local packing does not publish to NuGet.
