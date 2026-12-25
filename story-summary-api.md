# Local summary requests — SDK 1.28 / host 70

`IPluginContext.StorySummaryService` is an optional `IPluginStorySummaryService` for summarizing caller-supplied prose. Declare `ai.summarize`. This service is separate from [native continuity memory](story-memory-api.md): it returns a proposal and does not persist a memory record, edit a manuscript or change a browser document.

```csharp
IPluginStorySummaryService service = context.StorySummaryService
    ?? throw new NotSupportedException("Host 70 or newer is required.");
PluginStorySummaryProfile profile = await service.GetProfileAsync(cancellationToken);
var request = new PluginStorySummaryRequest(
    HistoricalText: completeHistoricalProse,
    PreviousSummary: null,
    MaximumWords: 500,
    ExpectedIdentity: profile.Identity);
PluginStorySummaryResult proposal = await service.SummarizeAsync(request, progress, cancellationToken);
// Recheck captured source freshness, then review before applying anywhere.
```

The profile identifies the selected local model, language and algorithm. `ExpectedIdentity` is required and at most 512 UTF-16 characters; the result identity must match. For incremental requests, send only newly historical prose with `PreviousSummary` from the same profile. Changes to earlier source, model, language, algorithm or word budget require a full reconstruction; never reuse an incompatible summary. Persist derived user content only through protected workspace storage, with enough provenance to detect these changes.

| Input/output | Limit |
| --- | --- |
| `HistoricalText` | Nonempty; at most 262,144 UTF-16 characters. |
| `PreviousSummary` | Optional; at most 65,536 UTF-16 characters. |
| `MaximumWords` | 100–4,000. |
| Result text | Nonempty plain text; at most 65,536 UTF-16 characters. |

Handle invalid requests, missing local provider/model and generation failures without applying partial output. Cancellation and requester/provider unload revoke work and reject late results. Requests do not download components or start chapter-generation/research workflows. Provider registration is restricted to a host-verified component; an ordinary plugin signature or capability cannot grant it.

SDK 1.28 also exposes optional `PluginAiGenerationPasteActionContext.Progress` for the current cancellable toolbar invocation. Report status there and pass `action.CancellationToken` to summary work. **Cancel action** cancels this invocation; a separate browser preview has its own lifetime. Do not retain progress callbacks or invocation tokens for long-lived observation.

Default interface members preserve implementations running against the current SDK. They do not add new members to an older installed SDK binary. Set `minHostVersion` to `70.0` for this API and check for a missing service. See [compilable recipes](SamplePlugins/Arclyra.SdkExamples/README.md).

## Live summary progress (SDK 1.32 / host 86)

Existing `IPluginStorySummaryService.SummarizeAsync` and `IPluginStoryMemoryService.RequestFreshAsync` retain their `IProgress<string>?` parameter. When the supplied progress object also implements `IPluginStorySummaryProgress`, the local summarizer can report `PluginStorySummaryProgress(Status, PreviewText, CompletedSourceCharacters, TotalSourceCharacters)`.

```csharp
sealed class SummaryProgress : IPluginStorySummaryProgress
{
    private readonly IProgress<string> statuses;
    private readonly IProgress<PluginStorySummaryProgress> previews;

    public SummaryProgress(Action<string> onStatus,
                           Action<PluginStorySummaryProgress> onPreview)
    {
        statuses = new Progress<string>(onStatus);
        previews = new Progress<PluginStorySummaryProgress>(onPreview);
    }

    public void Report(string value) => statuses.Report(value);
    public void Report(PluginStorySummaryProgress value) => previews.Report(value);
}
```

The preview is provisional and bounded to 65,536 UTF-16 characters. Null means no preview update, while empty text clears a prior attempt. Source-character counters advance after validated input chunks, not according to predicted generated output. Never display the counts as a fabricated model-completion percentage. Discard transient previews on failure, cancellation or source invalidation; never log or persist them. Only the final successful summary result is authoritative. Existing status-only providers continue working; typed consumers require host 86 and the new SDK contract.

## Measured summary stage progress (SDK 1.65 / host 274)

Consumers using `IPluginStorySummaryProgress` can read optional `StageProgress` on
typed updates. Providers can report a measured current-stage percentage or a
detail such as the number of words produced so far. The existing preview and
source-character counters retain their meaning. Existing string-only callbacks
continue to receive status updates. See [current-stage progress](ai-generation-api.md#current-stage-progress-sdk-165--host-274).

## Preferred summary word ceiling (SDK 1.66 / host 278)

`IPluginStorySummaryService.PreferredMaximumWords` supplies an initial budget
without running inference. Access requires `ai.summarize`. The Arclyra AI
provider exposes its configured ceiling from 100 to 4,000. The default interface
member returns 500, and the host also returns 500 when the provider is unavailable
or reports a value outside that range. The host reads the preference when opening
Generated versions and lets the author choose a different budget for that window.

Set `minHostVersion` to `278.0` if you read this property. Use it to initialize
the UI, then pass the chosen `MaximumWords` in the summary or native memory request.
Each request's explicit budget takes precedence.
