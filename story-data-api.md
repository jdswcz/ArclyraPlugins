# Story data API

`IPluginContext.StoryDataService` exposes capability-gated story snapshots and explicit host-owned mutations through `IPluginStoryDataService`. Mutating through the service lets Arclyra preserve observable collection tracking, automatic saves, computed counts, and event publication.

## Required capabilities

- `story.read` for `GetStories`, `GetStory`, global entry reads, and source-entry reads exposed by the prompt context service.
- `story.write` for create/update/delete methods, global writing guidance/custom-entry additions, plugin metadata writes, and source-entry mutations.

## Snapshot reads

```csharp
IReadOnlyList<PluginStoryDto> stories = context.StoryDataService.GetStories();
PluginStoryDto? story = context.StoryDataService.GetStory(storyId);
IReadOnlyList<string> writingGuidance = context.StoryDataService.GetGlobalInstructions();
IReadOnlyList<PluginCharacterDto> characters = context.StoryDataService.GetGlobalCharacters();
IReadOnlyList<PluginItemDto> items = context.StoryDataService.GetGlobalItems();
IReadOnlyList<PluginCustomEntryDto> customEntries = context.StoryDataService.GetGlobalCustomEntries();
```

DTOs are snapshots, not live host objects. Re-read after mutating if you need current data.

SDK 1.7 / host 43 adds `PluginChapterDto.CurrentDraftContent`: the saved working manuscript revision, then the displayed revision, then the latest legacy generated draft if no structured revision exists. An intentionally empty revision remains empty. `Content` is the outline, and `GeneratedContent` is the legacy draft collection; neither identifies the selected working revision. Re-read `GetStory` on each generation to include saved author edits. Unsaved editor text is not included.

SDK **1.35 / host 115** adds the optional init-only `PluginChapterDto.CurrentDraftId` (no constructor/deconstruction change). It identifies the **structured working draft** when one exists, otherwise the **displayed structured draft**, whichever supplied `CurrentDraftContent`. If the content came solely from the latest legacy generated text, `CurrentDraftId` is `null` even if `CurrentDraftContent` is populated. Both values are `null` if there is no saved draft. The ID is a revision *identity*, not a content hash or change counter: edits may retain the same ID. Compare fresh snapshots and content when checking changes; use the host's source-bound generation lease for asynchronous generation.

```csharp
// Requires SDK 1.35, host >= 115 and story.read.
PluginStoryDto? current = context.StoryDataService.GetStory(storyId);
PluginChapterDto? chapterSnapshot = current?.Chapters.FirstOrDefault(c => c.Id == chapterId);
if (chapterSnapshot is not null)
{
    string? savedProse = chapterSnapshot.CurrentDraftContent;  // null if no saved prose
    string? revisionId = chapterSnapshot.CurrentDraftId;      // null for legacy-only text
    // The manuscript may change after this snapshot; re-read before acting.
}
```

Host 44 makes a successfully saved revision the current working revision, including edits to an older version in Manage generated content. Viewing revisions does not change Current; Use as current can explicitly select a different saved version. This fixes saved edits being omitted from the next chapter's context while another revision was still marked Current.

## Story and chapter mutations

```csharp
PluginStoryDto created = context.StoryDataService.CreateStory(
    new PluginCreateStoryRequest("New Story", "A short premise."));

PluginStoryDto renamed = context.StoryDataService.UpdateStory(
    new PluginUpdateStoryRequest(created.Id, "Renamed Story", created.BaseStoryInfo));

PluginChapterDto chapter = context.StoryDataService.CreateChapter(
    new PluginCreateChapterRequest(created.Id, "The protagonist discovers the map."));

PluginChapterDto updatedChapter = context.StoryDataService.UpdateChapter(
    new PluginUpdateChapterRequest(
        created.Id,
        chapter.Id,
        Content: "The protagonist follows the map into the storm."));

context.StoryDataService.DeleteChapter(created.Id, updatedChapter.Id);
context.StoryDataService.DeleteStory(created.Id);
```

`PluginCreateChapterRequest.GeneratedContent` and `PluginUpdateChapterRequest.GeneratedContent` replace the generated-draft collection when supplied.

Bulk `UpdateChapter.GeneratedContent` synchronizes canonical revisions and legacy
texts/links. Exact surviving texts retain their revision objects, IDs, metadata and
Current/Final selection across reordering; previously unseen text creates a new
revision. Retained identical texts keep their original relative occurrence order.
Reducing a group of identical revisions to only some occurrences is ambiguous and
throws `InvalidOperationException`; select the intended revision in the host UI
for deletion first. Removing all occurrences is unambiguous, subject to protection.
Removing/replacing Final, removing the last revision, or starting from inconsistent
storage also throws. A rejected bulk operation leaves the entire chapter unchanged,
including `Content` supplied in the same request. A null `GeneratedContent` leaves
revisions alone. To edit a specific revision while retaining its ID, use the
individual draft update method after re-reading its current index.

`CreateGeneratedDraft` also refuses inconsistent canonical/legacy storage with
`InvalidOperationException` before changing text, selections or conversation links.
Ask the author to keep the unsaved result and use **Recover missing versions** in
the host's **Review generated versions** window, then start a fresh save operation.
The host does not silently discard orphan links or reconcile conflicts on behalf
of a plugin. SDK signatures and capability requirements are unchanged.

## Entry mutations

Arclyra supports host-owned mutations for writing guidance, characters, items, world details, custom entries, and generated drafts.

```csharp
context.StoryDataService.AddInstruction(
    "Use close third-person narration.",
    storyId: story.Id);

PluginCharacterDto character = context.StoryDataService.CreateCharacter(
    new PluginCreateCharacterRequest(
        "Mira",
        Age: "29",
        Description: "A cartographer who distrusts magic.",
        StoryId: story.Id));

PluginItemDto item = context.StoryDataService.CreateItem(
    new PluginCreateItemRequest(
        "Brass compass",
        ItemInfo: "Points toward the holder's most costly choice.",
        StoryId: story.Id));

PluginWorldDetailDto worldDetail = context.StoryDataService.CreateWorldDetail(
    new PluginCreateWorldDetailRequest(story.Id, "The capital is built around a dormant crater."));

PluginCustomEntryDto custom = context.StoryDataService.CreateCustomEntry(
    new PluginCreateCustomEntryRequest("Scene motif", "Rain on old stone", story.Id));

PluginGeneratedDraftDto draft = context.StoryDataService.CreateGeneratedDraft(
    new PluginCreateGeneratedDraftRequest(story.Id, chapter.Id, "Generated chapter draft text."));
```

Individual generated-draft create/update/delete operations update both the canonical
revision and the legacy text list. Creating a chapter with initial generated texts
materializes distinct revision IDs immediately, including identical texts.
Deleting the last revision or a revision marked Final throws `InvalidOperationException`
with guidance; create another revision or clear Final in the host UI first.
Divergent canonical/legacy text, conversation links or ambiguous IDs also fail without
changing the chapter. Keep a backup for recovery; the host does not guess which version
to discard. Re-read the story immediately before using a legacy draft index. This
index-based SDK does not provide a durable handle for a retained UI selection.

Each model family has matching update and delete methods:

| Model family | Create | Update | Delete |
| --- | --- | --- | --- |
| Stories | `CreateStory` | `UpdateStory` | `DeleteStory` |
| Chapters | `CreateChapter` | `UpdateChapter` | `DeleteChapter` |
| Characters | `CreateCharacter` | `UpdateCharacter` | `DeleteCharacter` |
| Items | `CreateItem` | `UpdateItem` | `DeleteItem` |
| World details | `CreateWorldDetail` | `UpdateWorldDetail` | `DeleteWorldDetail` |
| Custom entries | `CreateCustomEntry` | `UpdateCustomEntry` | `DeleteCustomEntry` |
| Generated drafts | `CreateGeneratedDraft` | `UpdateGeneratedDraft` | `DeleteGeneratedDraft` |

For `DeleteCharacter`, `DeleteItem`, and `DeleteCustomEntry`, pass `PluginScopedEntryRequest` with the entry id and optional story id. Omitting the story id targets global entries.

## Plugin-owned metadata

Plugin metadata is key/value data owned by the current plugin. It does not grant access to host story content and should be used for small state such as migration markers, last-used options, or plugin feature flags.

```csharp
IReadOnlyDictionary<string, string> metadata = context.StoryDataService.GetPluginMetadata();

context.StoryDataService.SetPluginMetadata("lastTemplate", "three-act-summary");
context.StoryDataService.SetPluginMetadata("lastTemplate", null); // remove the key
```

## Prompt source entries

`IPluginPromptContextService` exposes a normalized source-entry API for writing guidance, world details (`StoryInformation` in SDK identifiers), characters, items, and custom entries. Use it when your plugin works across entry types.

```csharp
IReadOnlyList<PluginPromptSourceEntryDto> entries =
    context.PromptContextService.GetPromptSourceEntries(
        story.Id,
        PluginGenerationEntryType.Character,
        PluginSelectionScope.Story);

PluginPromptSourceEntryMutationResult result = context.PromptContextService.CreatePromptSourceEntry(
    new PluginPromptSourceEntryCreateRequest(
        PluginGenerationEntryType.StoryInformation,
        PluginSelectionScope.Story,
        "The royal archivists erase maps that show forbidden roads.",
        StoryId: story.Id));
```

`CreatePromptSourceEntry`, `UpdatePromptSourceEntry`, and `DeletePromptSourceEntry` require `story.write` and preserve the same host limits and observable model behavior as the typed story-data methods.

Story mutations can publish story, chapter, generated-draft, and transfer-related notifications; see [Events API](events.md) when your plugin needs to react to host changes.

Native reusable continuity summaries are exposed separately through the optional
[story memory service](story-memory-api.md) (SDK 1.30 / host 72). Story-data read/write
APIs do not authorize overwriting author-edited summaries.

## Story audio expression directions (SDK 1.64 / host 265)

The trusted story audio studio can save `PluginStoryAudioDirection.ExpressionId`
and `ExpressionSpans` through the existing chapter-scoped
`SaveDirectionsAsync` callback. The first sets a passage-wide expression preset.
Each `PluginStoryAudioExpressionSpan` overrides that preset over its range,
independently of speaker and delivery.

Order spans by `Start` and keep them non-overlapping. `Start` is a zero-based
offset and `Length` is measured in UTF-16 code units within the current
`SpokenText` or the original passage when `SpokenText` is null. Clear or remap
the ranges when the spoken wording changes. The host checks chapter and source
identity before saving the directions with the story. The manuscript remains
the source text for the story.
