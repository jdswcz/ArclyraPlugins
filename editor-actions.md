# Chapter editor actions

SDK 1.6 adds an optional, additive action surface for Arclyra's built-in chapter editor. It does not replace the editor and does not expose a WPF text control, mutable Story object, or unrestricted save callback to the plugin.

## Capability and registration

Declare `ui.editorActions`, then register one or more menus through `IPluginContext.ChapterEditorActionService`. Each action declares whether it inserts at the captured caret or replaces the captured selection, whether it requires a non-empty selection, and an asynchronous execution delegate.

The host owns menu placement, enabled state, keyboard behavior and invocation. The built-in chapter editor shows active registrations in its themed toolbar, disables selection-only actions until text is selected, and permits only one running action per editor. Registration ids must be stable and unique within the plugin.

## Invocation snapshot

`PluginChapterEditorSnapshot` is immutable and contains bounded chapter text plus story, chapter, document and revision identity. Selection start/length, selected text and caret offset all refer to the same captured revision. Content and replacement text are each limited to 262,144 characters.

Treat the snapshot as stale immediately after capture. Do not assume the live document still matches it after asynchronous generation or review.

## Guarded apply

### Read-only snapshot preflight (SDK 1.18 / host 56)

The unchanged context constructor now has optional init property
`Func<bool>? IsSnapshotCurrent`. It checks the current host workspace reference,
story reference, registration, editor-close token and document/revision/content/
selection/caret without preparing a change or consuming `ApplyAsync`. The host
marshals capture to its dispatcher; completion/disposal clears the delegate so a
retained preflight returns false without touching the editor. Text edited and
reverted still has a different host revision. The callback is a preflight, not a
lease; check after every await/review and before any current-source delivery.

Null is the compatible legacy default. Read-only tools that depend on current
source validation must require host 56 and reject missing preflight or missing
cancellable invocation lifetime. Existing writer behavior is unchanged and still
revalidates independently; there is no new capability, broad data service or editor
control access. SDK assembly identity remains 1.2.0.0.

### Single-use writer

`PluginChapterEditorActionContext.ApplyAsync` accepts replacement text only. The target caret or selection is fixed by the registration and captured snapshot; the plugin cannot choose an arbitrary range. The callback is single-use even when the host rejects the proposal.

The host returns `PluginChapterEditorApplyResult` with one of these states:

- `Applied`;
- `StaleDocument`;
- `EditorClosed`;
- `PluginUnavailable`;
- `InvalidReplacement`;
- `AlreadyUsed`.

The host must revalidate document identity, revision, editor lifetime, plugin lifetime and the captured range immediately before changing text. A rejected proposal must leave the document unchanged. The host remains responsible for dirty tracking, undo/redo, word count and save behavior.

## Plugin behavior

Generate and review proposed text without editing the document. Let the writer inspect and optionally edit the proposal before calling `ApplyAsync`. Support cancellation and discard, handle every non-applied status, and release owned windows and work during plugin shutdown.

Host 63 / SDK 1.23 adds optional chapter-action `SelectBrowserProviderAsync` for an
already-open captured owned manual browser. The guarded chapter invocation may use
the existing frame service while its original snapshot remains current. Selection
and subsequent reads revalidate editor/selection/document/revision/workspace and
browser identity; no global window fallback, automatic acceptance or save is granted.
This mirrors the existing entry-management browser handoff and preserves older constructors.

### SDK 1.29 / host 71: selection-or-document replacement

`PluginChapterEditorEditKind.ReplaceSelectionOrDocument` is an additive enum value
(`2`); `InsertAtCaret` (`0`) and `ReplaceSelection` (`1`) retain their behavior.
Register it with `RequiresSelection: false` to let an author explicitly rewrite
either the exact captured nonempty selection or, when its length is zero, the
complete captured document. Show that scope before generating/applying. A
whitespace-only target or replacement is rejected; whitespace selection never
escalates to a whole-document write. The host rechecks all original identity,
revision, content, selection and caret fields, applies one Undo transaction and
does not save. Host 71 also pins the workspace/story object references at apply,
revokes retained writers after invocation completion, and tracks selection/caret
revisions so moving away and back cannot revive a captured action.

No existing constructors, interface signatures or SDK assembly identity change.
Plugins using the new enum must declare minimum host `71.0`; older plugins retain
their insert/selection semantics.

See the [compilable editor example](SamplePlugins/Arclyra.SdkExamples/SdkUsageExamples.cs) for a reviewed selection-or-document action.

## Shared Markdown editor toolbar (host 119 and later)

The built-in Markdown editor exposes the verified Arclyra AI rewrite action in the Workspace draft and editable version buffers from host 119 and in Smart Builder's shared editor from host 120. The host pins the source and selection, checks the registration and target when applying, and revokes pending work on hide or unload. Accepting a proposal edits the buffer with Undo. The author still decides when to save.

Ordinary plugins continue to use their registered editor action menus. A plugin that replaces the editor supplies its own toolbar. These host integrations use the existing SDK editor action contracts.
